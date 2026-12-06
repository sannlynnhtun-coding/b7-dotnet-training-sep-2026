using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sep2026.GameShopWebApi.Domain;
using Sep2026.GameShopWebApi.Controllers;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;

// The regression only creates and removes its own uniquely named database.
var connectionString = new SqlConnectionStringBuilder(
    Environment.GetEnvironmentVariable("GAMESHOP_TEST_SQL")
    ?? "Server=.;Integrated Security=True;TrustServerCertificate=True;")
{
    InitialCatalog = "GameShopRegression_" + Guid.NewGuid().ToString("N")
};

var services = new ServiceCollection();
services.AddDbContext<GameShopAppDbContext>(options => options.UseSqlServer(connectionString.ConnectionString));
services.AddFeatures();
using var serviceProvider = services.BuildServiceProvider();
using var setupScope = serviceProvider.CreateScope();
var db = setupScope.ServiceProvider.GetRequiredService<GameShopAppDbContext>();

async Task<IActionResult> Invoke<TController>(Func<TController, Task<IActionResult>> action)
{
    await using var scope = serviceProvider.CreateAsyncScope();
    var controller = ActivatorUtilities.CreateInstance<TController>(scope.ServiceProvider);

    return await action(controller);
}

try
{
    db.Database.EnsureCreated();
    var category = new ConsoleCategory { Name = "Test", HourlyRate = 10 };
    var console = new GameConsole { Category = category, ConsoleNumber = "A", CurrentStatus = "Available" };
    var secondConsole = new GameConsole { Category = category, ConsoleNumber = "B", CurrentStatus = "Available" };
    var game = new Game { Title = "First", TotalStock = 1, AvailableStock = 1 };
    var otherGame = new Game { Title = "Second", TotalStock = 1, AvailableStock = 1 };
    db.AddRange(category, console, secondConsole, game, otherGame);
    db.SaveChanges();
    DateTime start = DateTime.Today.AddDays(1).AddHours(10);
    var booking = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = console.Id, CustomerPhone = "123", StartTime = start.AddHours(-1), EndTime = start
    })));
    var bookingRaceStart = start.AddDays(4);
    var bookingRace = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ =>
        Invoke<BookingController>(controller => controller.CreateBooking(new()
        {
            ConsoleId = secondConsole.Id,
            CustomerPhone = "123",
            StartTime = bookingRaceStart,
            EndTime = bookingRaceStart.AddHours(1)
        }))));
    Assert(bookingRace.Count(result => result is OkObjectResult) == 1 &&
           bookingRace.Count(result => result is ConflictObjectResult) == 1,
        "Concurrent overlapping bookings must return one success and one conflict");
    Assert(await Invoke<BookingController>(controller => controller.DeleteBooking(int.MaxValue)) is NotFoundObjectResult,
        "Deleting an unknown booking must return 404");

    var request = new GameSessionModel.CreateRequest
    {
        ConsoleId = console.Id, StartTime = start, EndTime = start.AddHours(1), GameId = int.MaxValue
    };
    Assert(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(request)) is NotFoundObjectResult, "Unknown positive game ID must be rejected");
    request.GameId = game.Id;
    var session = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(request)));
    db.Entry(game).Reload();
    Assert(game.AvailableStock == 0, "Creation must reserve stock");
    Assert(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
    {
        ConsoleId = secondConsole.Id, GameId = game.Id, StartTime = start, EndTime = start.AddHours(1)
    })) is BadRequestObjectResult, "Out-of-stock games must be rejected");
    Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(booking.Id, new() { StartTime = start.AddMinutes(30), EndTime = start.AddMinutes(90) })) is ConflictObjectResult,
        "Booking changes must reject another session");
    var overlaps = (BookingModel.OverlapResponse)Ok(await Invoke<BookingController>(controller => controller.CheckBookings(start.AddMinutes(30), start.AddMinutes(90))));
    Assert(overlaps.OverlapSessions.Any(s => s.Id == session.Id), "Partial overlaps must be returned");
    Ok(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(session.Id, new() { GameId = otherGame.Id })));
    db.Entry(game).Reload(); db.Entry(otherGame).Reload();
    Assert(game.AvailableStock == 1 && otherGame.AvailableStock == 0, "Swap must return old stock and reserve new stock");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(session.Id)));
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(session.Id, true)));
    db.Entry(otherGame).Reload();
    Assert(otherGame.AvailableStock == 1, "Soft then hard delete must restore stock only once");

    // A completed booking and its session can be deleted in dependency order.
    var linkedRequest = new GameSessionModel.CreateRequest
    {
        ConsoleId = console.Id, BookingId = booking.Id, StartTime = start.AddHours(-1), EndTime = start, PaidAmount = 10
    };
    var linked = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(linkedRequest)));
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(linked.Id)));
    Assert(await Invoke<BookingController>(controller => controller.DeleteBooking(booking.Id, true)) is BadRequestObjectResult, "Hard delete must retain FK protection for soft-deleted sessions");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(booking.Id)));
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(linked.Id, true)));
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(booking.Id, true)));

    var results = await Task.WhenAll(new[] { console.Id, secondConsole.Id }.Select(id =>
        Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
        {
            ConsoleId = id, GameId = game.Id, StartTime = start.AddHours(2), EndTime = start.AddHours(3)
        }))));
    Assert(results.Count(r => r is OkObjectResult) == 1, "Concurrent sessions must not over-reserve one game copy");
    db.Entry(game).Reload();
    Assert(game.AvailableStock == 0, "Concurrent stock must remain zero");
    Assert(await Invoke<GamesController>(controller => controller.UpdateGame(game.Id, new() { AvailableStock = 1 })) is BadRequestObjectResult,
        "Reserved stock cannot be advertised as available");
    Assert(await Invoke<GamesController>(controller => controller.UpdateGame(game.Id, new() { TotalStock = 0 })) is BadRequestObjectResult,
        "Total stock must cover active sessions");
    var freeGame = new Game { Title = "Free", TotalStock = 2, AvailableStock = 2 };
    var gameOnlyCategory = new ConsoleCategory { Name = "GameOnly", HourlyRate = 10 };
    var categoryGame = new Game { Title = "Categorized", Category = gameOnlyCategory, TotalStock = 1, AvailableStock = 1 };
    var numberedCategory = new ConsoleCategory { Name = "Sequence", HourlyRate = 10 };
    var deletedCategory = new ConsoleCategory { Name = "Deleted", HourlyRate = 10, IsDeleted = true };
    var longCategory = new ConsoleCategory { Name = new string('L', 40), HourlyRate = 10 };
    db.AddRange(freeGame, categoryGame, numberedCategory, deletedCategory, longCategory);
    db.SaveChanges();
    Assert(await Invoke<GamesController>(controller => controller.UpdateGame(freeGame.Id, new() { AvailableStock = 3 })) is BadRequestObjectResult,
        "Available-only stock patch cannot exceed existing total");
    Assert(await Invoke<GamesController>(controller => controller.UpdateGame(freeGame.Id, new() { TotalStock = 1 })) is BadRequestObjectResult,
        "Total-only stock patch cannot undercut existing available stock");
    Ok(await Invoke<GamesController>(controller => controller.UpdateGame(freeGame.Id, new() { TotalStock = 1, AvailableStock = 1 })));

    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(gameOnlyCategory.Id)) is BadRequestObjectResult,
        "Category deletion must query unloaded game children");
    Ok(await Invoke<GamesController>(controller => controller.DeleteGame(categoryGame.Id)));
    Ok(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(gameOnlyCategory.Id)));
    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(gameOnlyCategory.Id, true)) is BadRequestObjectResult,
        "Hard category deletion must retain soft-deleted game FK protection");
    Ok(await Invoke<GamesController>(controller => controller.DeleteGame(categoryGame.Id, true)));
    Ok(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(gameOnlyCategory.Id, true)));

    var firstNumbered = (GameConsoleModel.Response)Ok(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = numberedCategory.Id })));
    var secondNumbered = (GameConsoleModel.Response)Ok(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = numberedCategory.Id })));
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(firstNumbered.Id, true)));
    var reusedNumber = (GameConsoleModel.Response)Ok(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = numberedCategory.Id })));
    Assert(reusedNumber.ConsoleNumber != secondNumbered.ConsoleNumber, "Deleting a console must not cause number collisions");
    var concurrentConsoleResults = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ =>
        Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = numberedCategory.Id }))));
    var concurrentConsoles = concurrentConsoleResults.Select(result => (GameConsoleModel.Response)Ok(result)).ToArray();
    Assert(concurrentConsoles.Select(c => c.ConsoleNumber).Distinct().Count() == 2, "Concurrent console numbers must be unique");
    Assert(await Invoke<GameConsolesController>(controller => controller.UpdateGameConsole(reusedNumber.Id, new() { ConsoleNumber = secondNumbered.ConsoleNumber })) is ConflictObjectResult,
        "Duplicate explicit console rename must return conflict");
    await Invoke<GameConsolesController>(controller => controller.UpdateGameConsole(reusedNumber.Id, new() { CategoryId = numberedCategory.Id }));
    Assert(db.GameConsoles.AsNoTracking().Single(c => c.Id == reusedNumber.Id).ConsoleNumber == reusedNumber.ConsoleNumber,
        "Same-category update must not rename the console");
    var longNumber = (GameConsoleModel.Response)Ok(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = longCategory.Id })));
    Assert(longNumber.ConsoleNumber!.Length <= 20, "Generated number must fit its database column");
    Assert(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = deletedCategory.Id })) is BadRequestObjectResult,
        "Deleted categories cannot receive consoles");
    Assert(await Invoke<GamesController>(controller => controller.CreateGame(new() { CategoryId = deletedCategory.Id, Title = "Deleted category", TotalStock = 1 })) is BadRequestObjectResult,
        "Deleted categories cannot receive games");
    Assert(await Invoke<GamesController>(controller => controller.UpdateGame(freeGame.Id, new() { CategoryId = deletedCategory.Id })) is BadRequestObjectResult,
        "Games cannot be moved into deleted categories");
    Assert(await Invoke<GameConsolesController>(controller => controller.UpdateGameConsole(reusedNumber.Id, new() { CategoryId = deletedCategory.Id })) is BadRequestObjectResult,
        "Consoles cannot be moved into deleted categories");

    var cleanupConsole = new GameConsole { Category = category, ConsoleNumber = "Cleanup", CurrentStatus = "Available" };
    var cleanupGame = new Game { Title = "Cleanup", TotalStock = 1, AvailableStock = 1 };
    db.AddRange(cleanupConsole, cleanupGame);
    db.SaveChanges();
    var cleanupSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
    {
        ConsoleId = cleanupConsole.Id, GameId = cleanupGame.Id, StartTime = start.AddHours(4), EndTime = start.AddHours(5)
    })));
    foreach (DateTime invalidEnd in new[] { start.AddHours(4), start.AddHours(4).AddMinutes(-1) })
        Assert(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(cleanupSession.Id, new() { EndTime = invalidEnd })) is BadRequestObjectResult,
            "Session updates must reject zero or negative intervals");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(cleanupSession.Id)));
    Assert(await Invoke<GamesController>(controller => controller.DeleteGame(cleanupGame.Id, true)) is BadRequestObjectResult,
        "Hard game deletion must retain soft-deleted session FK protection");
    Assert(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(cleanupConsole.Id, true)) is BadRequestObjectResult,
        "Hard console deletion must retain soft-deleted session FK protection");
    Ok(await Invoke<GamesController>(controller => controller.DeleteGame(cleanupGame.Id)));
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(cleanupConsole.Id)));
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(cleanupSession.Id, true)));
    Ok(await Invoke<GamesController>(controller => controller.DeleteGame(cleanupGame.Id, true)));
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(cleanupConsole.Id, true)));

    var consoleOnlyCategory = new ConsoleCategory { Name = "ConsoleOnly", HourlyRate = 10 };
    db.ConsoleCategories.Add(consoleOnlyCategory);
    db.SaveChanges();
    var softConsole = (GameConsoleModel.Response)Ok(await Invoke<GameConsolesController>(controller => controller.CreateGameConsole(new() { CategoryId = consoleOnlyCategory.Id })));
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(softConsole.Id)));
    Ok(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(consoleOnlyCategory.Id)));
    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(consoleOnlyCategory.Id, true)) is BadRequestObjectResult,
        "Hard category deletion must retain soft-deleted console FK protection");
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(softConsole.Id, true)));
    Ok(await Invoke<ConsoleCategoriesController>(controller => controller.DeleteCategory(consoleOnlyCategory.Id, true)));

    var renamed = await Task.WhenAll(new[] { secondNumbered.Id, concurrentConsoles[0].Id }.Select(id =>
        Invoke<GameConsolesController>(controller => controller.UpdateGameConsole(id, new() { ConsoleNumber = "Same-Race-Number" }))));
    Assert(renamed.Count(r => r is OkObjectResult) == 1 && renamed.Count(r => r is ConflictObjectResult) == 1,
        "Concurrent console renames must return one success and one conflict");

    var futureStart = start.AddDays(1);
    foreach (DateTime invalidEnd in new[] { futureStart, futureStart.AddMinutes(-1) })
    {
        Assert(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = reusedNumber.Id, CustomerPhone = "123", StartTime = futureStart, EndTime = invalidEnd })) is BadRequestObjectResult,
            "Bookings must reject zero or negative intervals");
        Assert(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new() { ConsoleId = reusedNumber.Id, StartTime = futureStart, EndTime = invalidEnd })) is BadRequestObjectResult,
            "Sessions must reject zero or negative intervals");
    }
    Assert(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = reusedNumber.Id, CustomerPhone = "123", StartTime = futureStart, EndTime = futureStart.AddHours(1), DepositAmount = -1 })) is BadRequestObjectResult,
        "Negative deposits must be rejected");
    Assert(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = reusedNumber.Id, CustomerPhone = "123", StartTime = futureStart, EndTime = futureStart.AddHours(1), DepositAmount = 11 })) is BadRequestObjectResult,
        "Deposits above total must be rejected");
    var deposited = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = reusedNumber.Id, CustomerPhone = "123", StartTime = futureStart, EndTime = futureStart.AddHours(1), DepositAmount = 5
    })));
    foreach (DateTime invalidEnd in new[] { futureStart, futureStart.AddMinutes(-1) })
        Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(deposited.Id, new() { EndTime = invalidEnd })) is BadRequestObjectResult,
            "Booking updates must reject zero or negative intervals");
    Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(deposited.Id, new() { DepositAmount = -1 })) is BadRequestObjectResult,
        "Booking updates must reject negative deposits");
    Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(deposited.Id, new() { EndTime = futureStart.AddMinutes(15) })) is BadRequestObjectResult,
        "Shortening a booking cannot leave deposit above the new total");
    var extended = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.UpdateBooking(deposited.Id, new() { EndTime = futureStart.AddHours(2), DepositAmount = 15 })));
    Assert(extended.DepositAmount == 15 && extended.TotalAmount == 20, "Deposit validation must use the effective new total");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(deposited.Id)));
    Assert(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(reusedNumber.Id, true)) is BadRequestObjectResult,
        "Hard console deletion must retain soft-deleted booking FK protection");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(deposited.Id, true)));
    Ok(await Invoke<GameConsolesController>(controller => controller.DeleteGameConsole(reusedNumber.Id, true)));
    var durationConsole = new GameConsole { Category = category, ConsoleNumber = "Duration", CurrentStatus = "Available" };
    db.GameConsoles.Add(durationConsole);
    db.SaveChanges();
    DateTime durationStart = start.AddDays(2);
    foreach (double hours in new[] { 8d, 24d })
    {
        Assert(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = durationConsole.Id, CustomerPhone = "123", StartTime = durationStart, EndTime = durationStart.AddHours(hours) })) is BadRequestObjectResult,
            "Bookings must end within business hours on the requested day");
        Assert(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new() { ConsoleId = durationConsole.Id, StartTime = durationStart, EndTime = durationStart.AddHours(hours) })) is BadRequestObjectResult,
            "Sessions must end within business hours on the requested day");
    }
    var durationBooking = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = durationConsole.Id, CustomerPhone = "123", StartTime = durationStart, EndTime = durationStart.AddHours(1) })));
    Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(durationBooking.Id, new() { EndTime = durationStart.AddHours(8) })) is BadRequestObjectResult,
        "Booking updates must stay within business hours");
    Ok(await Invoke<BookingController>(controller => controller.UpdateBooking(durationBooking.Id, new() { EndTime = durationStart.AddHours(7) })));
    Assert(db.Bookings.AsNoTracking().Single(b => b.Id == durationBooking.Id).TotalHours == 7m,
        "Bookings may end exactly at closing");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(durationBooking.Id, true)));
    var durationSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new() { ConsoleId = durationConsole.Id, StartTime = durationStart, EndTime = durationStart.AddHours(1) })));
    Assert(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(durationSession.Id, new() { EndTime = durationStart.AddHours(8) })) is BadRequestObjectResult,
        "Session updates must stay within business hours");
    Ok(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(durationSession.Id, new() { EndTime = durationStart.AddHours(7) })));
    Assert(db.GameSessions.AsNoTracking().Single(b => b.Id == durationSession.Id).TotalHours == 7m,
        "Sessions may end exactly at closing");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(durationSession.Id, true)));

    var earliestConsole = new GameConsole { Category = category, ConsoleNumber = "Earliest", CurrentStatus = "Available" };
    db.GameConsoles.Add(earliestConsole);
    db.SaveChanges();
    var earliestBooking = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = earliestConsole.Id, CustomerPhone = "123", StartTime = DateTime.MinValue.AddHours(9), EndTime = DateTime.MinValue.AddHours(10)
    })));
    var earliestSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
    {
        ConsoleId = earliestConsole.Id, BookingId = earliestBooking.Id, StartTime = DateTime.MinValue.AddHours(9), EndTime = DateTime.MinValue.AddHours(10), PaidAmount = 10
    })));
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(earliestSession.Id, true)));
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(earliestBooking.Id, true)));

    var expensive = new ConsoleCategory { Name = "Expensive", HourlyRate = 9999999999999999.99m };
    var expensiveConsole = new GameConsole { Category = expensive, ConsoleNumber = "Expensive-1", CurrentStatus = "Available" };
    db.GameConsoles.Add(expensiveConsole);
    db.SaveChanges();
    Assert(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = expensiveConsole.Id, CustomerPhone = "123", StartTime = durationStart, EndTime = durationStart.AddHours(2) })) is BadRequestObjectResult,
        "Booking total must fit decimal(18,2)");
    Assert(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new() { ConsoleId = expensiveConsole.Id, StartTime = durationStart, EndTime = durationStart.AddHours(2) })) is BadRequestObjectResult,
        "Session total must fit decimal(18,2)");
    var expensiveBooking = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new() { ConsoleId = expensiveConsole.Id, CustomerPhone = "123", StartTime = durationStart, EndTime = durationStart.AddHours(1) })));
    Assert(await Invoke<BookingController>(controller => controller.UpdateBooking(expensiveBooking.Id, new() { EndTime = durationStart.AddHours(2) })) is BadRequestObjectResult,
        "Booking total update must reject SQL overflow");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(expensiveBooking.Id, true)));
    var expensiveSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new() { ConsoleId = expensiveConsole.Id, StartTime = durationStart, EndTime = durationStart.AddHours(1) })));
    Assert(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(expensiveSession.Id, new() { EndTime = durationStart.AddHours(2) })) is BadRequestObjectResult,
        "Session total update must reject SQL overflow");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(expensiveSession.Id, true)));

    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.CreateConsoleCategory(new() { Name = " ", HourlyPrice = 5000 })) is BadRequestObjectResult,
        "Whitespace category names must be rejected");
    Assert(await Invoke<GamesController>(controller => controller.CreateGame(new() { Title = " ", TotalStock = 1 })) is BadRequestObjectResult,
        "Whitespace game titles must be rejected");
    var priced = (ConsoleCategoryModel.Response)Ok(await Invoke<ConsoleCategoriesController>(controller => controller.CreateConsoleCategory(new() { Name = "Price", HourlyPrice = 6000 })));
    var minimum = (ConsoleCategoryModel.Response)Ok(await Invoke<ConsoleCategoriesController>(controller => controller.UpdateCategory(priced.Id, new() { HourlyPrice = 5000 })));
    Assert(minimum.HourlyPrice == 5000, "Minimum hourly price must work on update as on create");
    var centConsole = new GameConsole { CategoryId = priced.Id, ConsoleNumber = "Cents", CurrentStatus = "Available" };
    db.GameConsoles.Add(centConsole);
    db.SaveChanges();
    DateTime centStart = start.AddDays(3);
    var roundedCreate = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = centConsole.Id, CustomerPhone = "123", StartTime = centStart, EndTime = centStart.AddHours(1).AddMilliseconds(-1), DepositAmount = 5000
    })));
    Assert(roundedCreate.TotalAmount == 5000, "Deposit validation must compare the SQL-rounded bill on create");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(roundedCreate.Id, true)));
    var fractionalDeposit = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = centConsole.Id, CustomerPhone = "123", StartTime = centStart, EndTime = centStart.AddHours(1).AddMilliseconds(-1), DepositAmount = 5000.004m
    })));
    Assert(fractionalDeposit.DepositAmount == 5000 && fractionalDeposit.TotalAmount == 5000, "Fractional deposit must compare and return stored cents");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(fractionalDeposit.Id, true)));
    var roundedUpdate = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = centConsole.Id, CustomerPhone = "123", StartTime = centStart, EndTime = centStart.AddHours(1), DepositAmount = 5000
    })));
    var fractionalUpdate = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.UpdateBooking(roundedUpdate.Id, new() { DepositAmount = 5000.004m })));
    Assert(fractionalUpdate.DepositAmount == 5000, "Fractional deposit updates must use stored cents");
    var shortened = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.UpdateBooking(roundedUpdate.Id, new()
    {
        EndTime = centStart.AddHours(1).AddMilliseconds(-1)
    })));
    Assert(shortened.TotalAmount == 5000 && shortened.DepositAmount == 5000, "One-millisecond shortening must compare the SQL-rounded bill");
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(roundedUpdate.Id, true)));
    var centSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
    {
        ConsoleId = centConsole.Id, StartTime = centStart, EndTime = centStart.AddHours(1).AddMilliseconds(-1), PaidAmount = 5000.004m
    })));
    Assert(centSession.PaidAmount == 5000, "Session create payment must use stored cents");
    Assert(centSession.TotalAmount == 5000, "Session create bill must round to stored cents");
    var centSessionUpdate = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.UpdateGameSession(centSession.Id, new()
    {
        EndTime = centStart.AddHours(1).AddMilliseconds(-2), PaidAmount = 5000.004m
    })));
    Assert(centSessionUpdate.PaidAmount == 5000, "Session payment update must use stored cents");
    Assert(centSessionUpdate.TotalAmount == 5000, "Session update bill must round to stored cents");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(centSession.Id, true)));
    var paidBooking = (BookingModel.Response)Ok(await Invoke<BookingController>(controller => controller.CreateBooking(new()
    {
        ConsoleId = centConsole.Id, CustomerPhone = "123", StartTime = centStart, EndTime = centStart.AddHours(1), DepositAmount = 4999.995m
    })));
    var paidSession = (GameSessionModel.Response)Ok(await Invoke<GameSessionsController>(controller => controller.CreateGameSession(new()
    {
        ConsoleId = centConsole.Id, BookingId = paidBooking.Id, StartTime = centStart, EndTime = centStart.AddHours(1), PaidAmount = 0.004m
    })));
    Assert(paidSession.PaidAmount == 5000, "Booked payments must compare the sum of stored deposit/payment cents");
    Ok(await Invoke<GameSessionsController>(controller => controller.DeleteGameSession(paidSession.Id, true)));
    Ok(await Invoke<BookingController>(controller => controller.DeleteBooking(paidBooking.Id, true)));
    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.UpdateCategory(priced.Id, new() { HourlyPrice = 4999 })) is BadRequestObjectResult,
        "Below-minimum hourly price must be rejected");
    Assert(await Invoke<ConsoleCategoriesController>(controller => controller.UpdateCategory(priced.Id, new() { Name = " " })) is BadRequestObjectResult,
        "Whitespace category updates must be rejected");

    object[] invalidRequests =
    [
        new GamesModel.CreateRequest { Title = new string('x', 151), TotalStock = 1 },
        new GamesModel.CreateRequest { Title = " ", TotalStock = 1 },
        new GamesModel.UpdateRequest { TotalStock = -1 },
        new ConsoleCategoryModel.CreateRequest { Name = new string('x', 51), HourlyPrice = 5000 },
        new ConsoleCategoryModel.UpdateRequest { HourlyPrice = decimal.MaxValue },
        new BookingModel.CreateRequest { ConsoleId = 1, CustomerPhone = new string('1', 21), StartTime = start, EndTime = start.AddHours(1) },
        new BookingModel.UpdateRequest { DepositAmount = -1 },
        new BookingModel.UpdateRequest { BookingStatus = new string('x', 21) },
        new GameConsoleModel.UpdateRequest { ConsoleNumber = new string('x', 21) },
        new GameConsoleModel.UpdateRequest { CurrentStatus = new string('x', 21) },
        new GameConsoleModel.UpdateRequest { CategoryId = 0 },
        new GameSessionModel.CreateRequest { ConsoleId = 1, GameId = 0, StartTime = start, EndTime = start.AddHours(1) },
        new GameSessionModel.UpdateRequest { PaidAmount = decimal.MaxValue }
    ];
    Assert(invalidRequests.All(request => !Valid(request)), "Schema-bound request validation missed invalid input");
    Assert(Valid(new GamesModel.UpdateRequest()) && Valid(new GameConsoleModel.UpdateRequest { CurrentStatus = "Available" }) &&
        Valid(new ConsoleCategoryModel.UpdateRequest { HourlyPrice = 5000 }), "Optional fields or valid minimum values were rejected");
    Console.WriteLine("Game Shop SQL regression checks passed: stock bounds, deletion FKs, numbering/concurrency, categories, deposits, duration/money bounds and DTO validation.");
}
finally
{
    db.Database.EnsureDeleted();
}

static object Ok(IActionResult result) => result is OkObjectResult ok ? ok.Value! : throw new Exception($"Expected 200, got {result.GetType().Name}");
static void Assert(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static bool Valid(object request) => Validator.TryValidateObject(request, new ValidationContext(request), [], true);

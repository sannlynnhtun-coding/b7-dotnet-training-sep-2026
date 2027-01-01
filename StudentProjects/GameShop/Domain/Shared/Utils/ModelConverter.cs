using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using System.Text.Json;

namespace Sep2026.GameShop.Domain.Shared.Utils;

public static class ModelConverter
{
    public static GameConsoleResponse ToGameConsoleResponse(GameConsole gameConsole)
    {
        return new GameConsoleResponse {
            Id = gameConsole.Id,
            ConsoleNumber = gameConsole.ConsoleNumber,
            CategoryId = gameConsole.CategoryId,
            CurrentStatus = gameConsole.CurrentStatus,
            IsDeleted = gameConsole.IsDeleted,
        };
    }

    public static ConsoleCategoryResponse ToConsoleCategoryResponse(ConsoleCategory category)
    {
        return new ConsoleCategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            HourlyPrice = category.HourlyRate,
            IsDeleted = category.IsDeleted,
        };
    }

    public static GameResponse ToGameResponse(Game game)
    {
        return new GameResponse
        {
            Id = game.Id,
            Title = game.Title,
            CategoryId = game.CategoryId,
            TotalStock = game.TotalStock,
            AvailableStock = game.AvailableStock,
            IsDeleted = game.IsDeleted,
        };
    }

    public static CustomerResponse ToCustomerResponse(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            CustomerPhoneNumber = customer.CustomerPhoneNumber,
            CustomerEmail = customer.CustomerEmail,
            IsDeleted = customer.IsDeleted,
        };
    }
    public static CustomerBookingListResponse ToCustomerBookingListResponse(Customer customer ,List<Booking> bookingList)
    {
        List<BookingResponse> bookingResponse = bookingList.Select(ToBookingResponse).ToList();
        return new CustomerBookingListResponse
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            CustomerPhoneNumber = customer.CustomerPhoneNumber,
            CustomerEmail = customer.CustomerEmail,
            IsDeleted = customer.IsDeleted,
            bookingList = bookingResponse
        };
    }
    public static CustomerGameSessionListResponse ToCustomerGameSessionListResponse(Customer customer,List<GameSession> sessionList)
    {
        List<GameSessionResponse> gameSessions = sessionList.Select(ToGameSessionResponse).ToList();
        return new CustomerGameSessionListResponse
        {
            Id = customer.Id,
            CustomerName = customer.CustomerName,
            CustomerPhoneNumber = customer.CustomerPhoneNumber,
            CustomerEmail = customer.CustomerEmail,
            IsDeleted = customer.IsDeleted,
            gameSessionList = gameSessions
        };

    }

    public static BookingResponse ToBookingResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            ConsoleId = booking.ConsoleId,
            CustomerId = booking.CustomerId,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            TotalHours = booking.TotalHours,
            TotalAmount = booking.TotalAmount,
            DepositAmount = booking.DepositAmount,
            BookingStatus = booking.BookingStatus,
            CreatedAt = booking.CreatedAt,
            UpdatedAt = booking.UpdatedAt,
            IsDeleted = booking.IsDeleted,
        };
    }

    public static GameSessionResponse ToGameSessionResponse(this GameSession session)
    {
        return new GameSessionResponse
        {
            Id = session.Id,
            BookingId = session.BookingId,
            CustomerId = session.CustomerId,
            ConsoleId = session.ConsoleId,
            GameId = session.GameId,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            TotalHours = session.TotalHours,
            TotalAmount = session.TotalAmount,
            PaidAmount = session.PaidAmount,
            CreatedAt = session.CreatedAt,
            UpdatedAt = session.UpdatedAt,
            IsActive = session.IsActive,
            IsDeleted = session.IsDeleted,
        };
    }
    public static GameSessionResponse ToGameSessionResponseWithPointMessage(GameSession session,string pointSystemMessage)
    {
        return new GameSessionResponseWithPointMessage
        {
            Id = session.Id,
            LoyaltyPointMessage = pointSystemMessage,
            BookingId = session.BookingId,
            CustomerId = session.CustomerId,
            ConsoleId = session.ConsoleId,
            GameId = session.GameId,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            TotalHours = session.TotalHours,
            TotalAmount = session.TotalAmount,
            PaidAmount = session.PaidAmount,
            CreatedAt = session.CreatedAt,
            UpdatedAt = session.UpdatedAt,
            IsActive = session.IsActive,
            IsDeleted = session.IsDeleted,
        };
    }
    public static ClaimRewardRequest ToClaimRewardRequest(CustomClaimRewardRequest request)
    {
        return new ClaimRewardRequest
        {
            ExternalUserId = $"customer-{request.CustomerId}",
            RewardId = request.RewardId,
            ReferenceId = Guid.NewGuid().ToString(),
        };
    }


    //Custom json to dto and dto to json with naming rules
    public static T ToObjectResponse<T>(string json)
    {
        var option = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        var obj = JsonSerializer.Deserialize<T>(json,option)!;
        return obj;
    }

    public static string ToJsonString<T>(T obj)
    {
        var option = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        string json = JsonSerializer.Serialize(obj,option);
        return json;
    }

}

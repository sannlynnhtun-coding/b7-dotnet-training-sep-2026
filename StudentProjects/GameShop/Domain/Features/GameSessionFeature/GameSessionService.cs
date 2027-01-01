using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Features.CustomerFeature;
using Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Shared.Utils;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Features.GameSessionFeature;

public class GameSessionService : IGameSessionService
{
    private readonly GameShopAppDbContext _db;
    private readonly IPointSystemService _pointSystemService;
    public GameSessionService(GameShopAppDbContext db, IPointSystemService pointSystemService)
    {
        _db = db;
        _pointSystemService = pointSystemService;
    }
    //Get all game sessions
    public async Task<List<GameSessionResponse>> GetAllGameSessionsAsync()
    {
        List<GameSession> gameSessions = await _db.GameSessions.ToListAsync();
        List<GameSessionResponse> responses = gameSessions.Select(ModelConverter.ToGameSessionResponse).ToList();
        return responses;
    }
    //Get game session by Id
    public async Task<GameSessionResponse> GetGameSessionByIdAsync(int id)
    {
        GameSession? gameSession = await _db.GameSessions.FirstOrDefaultAsync(g => g.Id == id);
        if (gameSession == null)
            throw new GameShopServiceException($"Game session with Id {id} is not found.", GameShopFailure.NotFound);
        var response = ModelConverter.ToGameSessionResponse(gameSession);
        return response;
    }

    //create game session
    public async Task<GameSessionResponse> CreateGameSessionAsync(CreateGameSessionRequest createRequest)
    {
        #region start processing game session creation
        await using var transaction = await _db.BeginSchedulingTransactionAsync();

        if (createRequest == null)
            throw new GameShopServiceException("Body must be defined");

        if (!createRequest.ConsoleId.HasValue)
            throw new GameShopServiceException("Must define a seat or game console for this session.");

        if (!createRequest.CustomerId.HasValue)
            throw new GameShopServiceException("CustomerId is required.");

        bool customerExists = await _db.Customers.AnyAsync(c => c.Id == createRequest.CustomerId.Value && !c.IsDeleted);
        if (!customerExists)
            throw new GameShopServiceException($"Customer with Id {createRequest.CustomerId.Value} is not found.", GameShopFailure.NotFound);

        //check console
        var reqConsole = _db.GameConsoles
            .Include(g => g.Category)
            .FirstOrDefault(g =>
                g.Id == createRequest.ConsoleId.Value &&
                g.CurrentStatus.ToLower() == "available" &&
                g.IsDeleted == false
             );

        if (reqConsole == null)
            throw new GameShopServiceException($"Console with Id {createRequest.ConsoleId.Value} is currently unavailabe.");

        //check time interval
        if (!createRequest.StartTime.HasValue || !createRequest.EndTime.HasValue)
            throw new GameShopServiceException("Time interval must be defined.");

        if (createRequest.StartTime.Value >= createRequest.EndTime.Value)
            throw new GameShopServiceException("EndTime should not come first.");

        //check game ( allowed null )
        // note : this field can be null.later owner can add this.
        Game? reqGame = null;
        if (createRequest.GameId.HasValue)
        {
            reqGame = _db.Games.FirstOrDefault(game => game.Id == createRequest.GameId && game.IsDeleted == false);
            if (reqGame == null)
                throw new GameShopServiceException("Game is not found.", GameShopFailure.NotFound);
            if (reqGame.AvailableStock <= 0)
                throw new GameShopServiceException("Game is currently out of stock.");

        }

        if (createRequest.BookingId.HasValue && createRequest.BookingId.Value <= 0)
            throw new GameShopServiceException("Invalid booking ID.");
        if (createRequest.PaidAmount < 0)
            throw new GameShopServiceException("Paid amount cannot be negative.");
        decimal paidAmount = decimal.Round(createRequest.PaidAmount, 2, MidpointRounding.AwayFromZero);
        if (paidAmount > 9999999999999999.99m)
            throw new GameShopServiceException("Paid amount exceeds the supported limit.");

        //check booking if user provide bookingId value ( allowed null )
        //note : owner doesn't care about late, the endTime will be the same as booked endTme.
        bool isBooking = false;
        decimal totalAmount = 0;
        if (createRequest.BookingId.HasValue && createRequest.BookingId.Value > 0)
        {

            //check booking
            var reqBooking = _db.Bookings
                .FirstOrDefault(booking =>
                    booking.Id == createRequest.BookingId &&
                    booking.BookingStatus.ToLower() != "cancelled" &&
                    booking.BookingStatus.ToLower() != "completed" &&
                    booking.IsDeleted == false
                    );
            if (reqBooking == null)
                throw new GameShopServiceException($"Booking with Id {createRequest.BookingId} doesn't exist or is already cancelled   or completed", GameShopFailure.NotFound);

            if (createRequest.ConsoleId != reqBooking.ConsoleId)
                throw new GameShopServiceException($"Booking with Id {createRequest.BookingId} didn't register game console ( {reqConsole.ConsoleNumber} )");

            if (createRequest.CustomerId.Value != reqBooking.CustomerId)
                throw new GameShopServiceException($"Booking with Id {createRequest.BookingId} belongs to a different customer.");

            //check if costumer arrived earlier than book starttime.Owner will ask them to wait.
            if (reqBooking.StartTime - createRequest.StartTime.Value > TimeSpan.FromMinutes(5))
                throw new GameShopServiceException($"Current session startTime is earlier than booked startTime.");

            //check if costumer arrived after the endTime.
            if (createRequest.StartTime.Value >= reqBooking.EndTime)
                throw new GameShopServiceException($"This session is  already expire");

            //check totalAmount vs depositAmount
            var totalPaidAmount = paidAmount + reqBooking.DepositAmount;
            if (totalPaidAmount < reqBooking.TotalAmount)
                throw new GameShopServiceException($"Insufficent amount.Required amount is {reqBooking.TotalAmount - totalPaidAmount}mmk.");

            if (totalPaidAmount > reqBooking.TotalAmount)
                throw new GameShopServiceException($"Exceeded amount {totalPaidAmount - reqBooking.TotalAmount}");

            isBooking = true;
            totalAmount = reqBooking.TotalAmount;
            //update booking if this transaction success.
            reqBooking.BookingStatus = "Completed";
            reqBooking.UpdatedAt = DateTime.Now;

            paidAmount = totalPaidAmount;
            createRequest.EndTime = reqBooking.EndTime;// to make sure the booking endtime is the same.

        }
        else
        {
            //check the walkin paid ammount is sufficient for the total amount ( hourly rate * total hours )
            decimal hourlyRate = reqConsole.Category.HourlyRate;
            if (paidAmount < hourlyRate)
                throw new GameShopServiceException($"Insufficient amount. Required amount is {hourlyRate}mmk per hour.");
        }

        //check if the time interval is within the business hour range ( 9 AM to 5 PM )
        DateTime businessStartTime = createRequest.StartTime.Value.Date.AddHours(9);
        DateTime businessEndTime = createRequest.StartTime.Value.Date.AddHours(17);
        if (businessStartTime > createRequest.StartTime.Value || businessEndTime < createRequest.EndTime.Value)
            throw new GameShopServiceException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");

        //check time interval for booking and session
        //rule : checking bookings is for walkin customers , checking session is for duplicate detection (double creation of session).
        bool isBookingExist = false;
        if (!isBooking)
        {
            isBookingExist = _db.Bookings
            .Any(booking =>
                booking.ConsoleId == createRequest.ConsoleId &&
                booking.StartTime < createRequest.EndTime.Value &&
                booking.EndTime > createRequest.StartTime.Value &&
                booking.BookingStatus.ToLower() != "completed" &&
                booking.BookingStatus.ToLower() != "cancelled" &&
                booking.IsDeleted == false
            );
        }

        //final check of the booking customer
        //note: this block can be move to booking check statement but I kept this here for visibility
        else
        {
            isBookingExist = _db.Bookings
           .Any(booking =>
               booking.Id != createRequest.BookingId &&
               booking.ConsoleId == createRequest.ConsoleId &&
               booking.StartTime < createRequest.EndTime.Value &&
               booking.EndTime > createRequest.StartTime.Value &&
               booking.BookingStatus.ToLower() != "completed" &&
               booking.BookingStatus.ToLower() != "cancelled" &&
               booking.IsDeleted == false
            );



        }

        bool isSessionExist = _db.GameSessions
            .Any(session =>
                session.ConsoleId == createRequest.ConsoleId &&
                session.StartTime < createRequest.EndTime.Value &&
                session.EndTime > createRequest.StartTime.Value &&
                session.IsActive &&
                session.IsDeleted == false

            );
        //note : is this seat has session ? , if it is booking, is there overlapbooking ?
        if (isSessionExist || isBookingExist)
            throw new GameShopServiceException($"Cannot create session due to conflict with bookings or sessions");

        //calculate totalhours and total amount for both type of customer
        TimeSpan sessionDuration = createRequest.EndTime.Value - createRequest.StartTime.Value;
        decimal totalHours = (decimal)sessionDuration.TotalHours;
        if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
            throw new GameShopServiceException("Duration exceeds the supported 99.99 hours.");

        if (!isBooking)
            totalAmount = decimal.Round(reqConsole.Category.HourlyRate * totalHours, 2, MidpointRounding.AwayFromZero);

        if (totalAmount > decimal.MaxValue)
            throw new GameShopServiceException("Total amount exceeds the supported limit.");
        reqConsole.CurrentStatus = "Taken";

        //update stock number for taken game
        if (reqGame != null && reqGame.AvailableStock - 1 >= 0)
            reqGame.AvailableStock--;
        //reward point rule
        // if user buy the session more than specific hourly rate, they will get 1 point for each hour.


        GameSession newGameSession = new GameSession
        {
            BookingId = createRequest.BookingId.HasValue ? createRequest.BookingId.Value : null,
            CustomerId = createRequest.CustomerId.Value,
            ConsoleId = createRequest.ConsoleId.Value,
            GameId = createRequest.GameId.HasValue ? createRequest.GameId.Value : null,
            TotalHours = totalHours,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            StartTime = createRequest.StartTime.Value,
            EndTime = createRequest.EndTime.Value,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };


        _db.GameSessions.Add(newGameSession);

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to create session");

        await transaction.CommitAsync();
        #endregion

        #region call point system service to reward point for this customer
        var processEventRequest = new CustomAddPointRequest
        {
            CustomerId = createRequest.CustomerId.Value,
            CustomerAmount = totalAmount,
            EventKey = createRequest.EventKey!,
            ReferenceId = $"game-session-{newGameSession.Id}"
        };

        var pointResponse = await _pointSystemService.AddPointAsync(processEventRequest);
        #endregion
        var response = ModelConverter.ToGameSessionResponseWithPointMessage(newGameSession, pointResponse.Message);
        return response;

    }
    public async Task<GameSessionResponse> UpdateGameSessionAsync(int id, UpdateGameSessionRequest updateRequest)
    {
        #region process update
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        if (updateRequest == null)
            throw new GameShopServiceException("Must define a body");

        bool hasChanges = false;
        var targetSession = _db.GameSessions.FirstOrDefault(s => s.Id == id);

        if (targetSession == null)
            throw new GameShopServiceException($"Game session with Id {id} doesn't exist.", GameShopFailure.NotFound);

        if (targetSession.IsDeleted)
            throw new GameShopServiceException("Cannot update a deleted game session.");

        // Update customer
        if (updateRequest.CustomerId.HasValue)
        {
            bool customerExists = await _db.Customers.AnyAsync(c => c.Id == updateRequest.CustomerId.Value && !c.IsDeleted);
            if (!customerExists)
                throw new GameShopServiceException($"Customer with Id {updateRequest.CustomerId.Value} is not found.", GameShopFailure.NotFound);

            targetSession.CustomerId = updateRequest.CustomerId.Value;
            hasChanges = true;
        }

        // Update game with stock swap
        if (updateRequest.GameId.HasValue && updateRequest.GameId != targetSession.GameId)
        {
            var newGame = _db.Games.FirstOrDefault(g => g.Id == updateRequest.GameId.Value && g.IsDeleted == false);
            if (newGame == null)
                throw new GameShopServiceException("Game is not found.", GameShopFailure.NotFound);

            if (newGame.AvailableStock <= 0)
                throw new GameShopServiceException($"'{newGame.Title}' is currently out of stock.");

            // Return previous game back to stock
            if (targetSession.GameId.HasValue)
            {
                var oldGame = _db.Games.FirstOrDefault(g => g.Id == targetSession.GameId.Value);
                if (oldGame != null)
                {
                    oldGame.AvailableStock++;
                }
            }

            // Take new game from stock
            newGame.AvailableStock--;
            targetSession.GameId = newGame.Id;
            hasChanges = true;
        }

        // Update start and end time or schedule
        if (updateRequest.StartTime.HasValue || updateRequest.EndTime.HasValue)
        {
            DateTime newStartTime = updateRequest.StartTime ?? targetSession.StartTime;
            DateTime newEndTime = updateRequest.EndTime ?? targetSession.EndTime;

            if (newStartTime >= newEndTime)
                throw new GameShopServiceException("EndTime should not come first.");

            //check if the new interval is within the business hour range.
            DateTime businessStartTime = newStartTime.Date.AddHours(9);
            DateTime businessEndTime = newStartTime.Date.AddHours(17);

            if (businessStartTime > newStartTime || businessEndTime < newEndTime)
                throw new GameShopServiceException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");

            // Find overlap booking for this console
            bool isBookingExist = _db.Bookings
                .Any(booking =>
                    booking.ConsoleId == targetSession.ConsoleId &&
                    booking.StartTime < newEndTime &&
                    booking.EndTime > newStartTime &&
                    booking.BookingStatus.ToLower() != "completed" &&
                    booking.BookingStatus.ToLower() != "cancelled" &&
                    booking.IsDeleted == false
                );

            // Find overlap session for this console (excluding itself)
            bool isSessionExist = _db.GameSessions
                .Any(session =>
                    session.Id != targetSession.Id &&
                    session.ConsoleId == targetSession.ConsoleId &&
                    session.StartTime < newEndTime &&
                    session.EndTime > newStartTime &&
                    session.IsActive &&
                    session.IsDeleted == false
                );

            if (isBookingExist || isSessionExist)
                throw new GameShopServiceException($"Cannot update session time.Conflict with sessions and bookings.", GameShopFailure.Conflict);

            targetSession.StartTime = newStartTime;
            targetSession.EndTime = newEndTime;

            // Recalculate duration, totalHours, and totalAmount
            TimeSpan duration = newEndTime - newStartTime;
            decimal totalHours = (decimal)duration.TotalHours;
            if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
                throw new GameShopServiceException("Duration exceeds the supported 99.99 hours.");

            decimal? hourlyRate = _db.GameConsoles
                .Include(c => c.Category)
                .FirstOrDefault(c => c.Id == targetSession.ConsoleId)?.Category?.HourlyRate;

            if (!hourlyRate.HasValue)
                throw new GameShopServiceException("Invalid console category", GameShopFailure.NotFound);

            targetSession.TotalHours = totalHours;
            decimal totalAmount = decimal.Round(totalHours * hourlyRate.Value, 2, MidpointRounding.AwayFromZero);
            if (totalAmount > 9999999999999999.99m)
                throw new GameShopServiceException("Total amount exceeds the supported limit.");
            targetSession.TotalAmount = totalAmount;
            hasChanges = true;
        }

        // Update PaidAmount
        if (updateRequest.PaidAmount.HasValue)
        {
            if (updateRequest.PaidAmount.Value < 0)
                throw new GameShopServiceException("Paid amount cannot be negative.");

            decimal paidAmount = decimal.Round(updateRequest.PaidAmount.Value, 2, MidpointRounding.AwayFromZero);
            if (paidAmount > 9999999999999999.99m)
                throw new GameShopServiceException("Paid amount exceeds the supported limit.");
            targetSession.PaidAmount = paidAmount;
            hasChanges = true;
        }

        // Update IsActive
        if (updateRequest.IsActive.HasValue && updateRequest.IsActive.Value != targetSession.IsActive)
        {
            var game = targetSession.GameId.HasValue
                ? _db.Games.FirstOrDefault(g => g.Id == targetSession.GameId.Value && !g.IsDeleted)
                : null;

            //check if the session is disable
            if (!updateRequest.IsActive.Value)
            {
                if (game != null && game.AvailableStock < game.TotalStock)
                    game.AvailableStock++;

                var console = _db.GameConsoles.FirstOrDefault(c => c.Id == targetSession.ConsoleId);
                if (console != null && console.CurrentStatus.ToLower() == "taken")
                    console.CurrentStatus = "Available";
            }
            //check if the session is reactivate
            else
            {
                if (game == null)
                    throw new GameShopServiceException("Game is not found.", GameShopFailure.NotFound);
                if (game.AvailableStock <= 0)
                    throw new GameShopServiceException($"'{game.Title}' is currently out of stock.");
                game.AvailableStock--;
            }

            targetSession.IsActive = updateRequest.IsActive.Value;
            hasChanges = true;
        }

        if (!hasChanges)
            throw new GameShopServiceException("No changes provided.");

        targetSession.UpdatedAt = DateTime.Now;

        int saveStatus = await _db.SaveChangesAsync();
        if (saveStatus <= 0)
            throw new GameShopServiceException("Unable to update game session.");

        await transaction.CommitAsync();
        #endregion


        //model transform
        var response = ModelConverter.ToGameSessionResponse(targetSession);
        return response;

    }
    public async Task<bool> DeleteGameSessionAsync(int id, bool isHardDelete = false)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        var targetSession = _db.GameSessions.FirstOrDefault(s => s.Id == id);
        if (targetSession == null)
            throw new GameShopServiceException($"Game session with Id {id} doesn't exist", GameShopFailure.NotFound);

        if (targetSession.IsActive)
        {
            if (targetSession.GameId.HasValue)
            {
                var game = _db.Games.FirstOrDefault(g => g.Id == targetSession.GameId.Value);
                if (game != null && game.AvailableStock < game.TotalStock)
                    game.AvailableStock++;
            }
            var console = _db.GameConsoles.FirstOrDefault(c => c.Id == targetSession.ConsoleId);
            if (console != null && console.CurrentStatus.Equals("Taken", StringComparison.OrdinalIgnoreCase))
                console.CurrentStatus = "Available";
        }

        if (isHardDelete)
        {
            _db.GameSessions.Remove(targetSession);
        }
        else
        {
            targetSession.IsActive = false;
            targetSession.IsDeleted = true;
            targetSession.UpdatedAt = DateTime.Now;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Failed to delete game session");

        await transaction.CommitAsync();

        return true;

    }
}

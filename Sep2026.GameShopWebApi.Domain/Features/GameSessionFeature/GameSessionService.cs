using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShopWebApi.Domain.Features.GameSessionFeature;

public class GameSessionService : IGameSessionService
{
    private readonly GameShopAppDbContext _db;
    public GameSessionService(GameShopAppDbContext db)
    {
        _db = db;
    }
    //Get all game sessions
    public async Task<List<GameSessionModel.Response>> GetAllGameSessionsAsync()
    {
        List<GameSession> gameSessions = await _db.GameSessions.ToListAsync();
        List<GameSessionModel.Response> responses = gameSessions.Select(ModelConverter.ConvertGameSessionResponse).ToList();
        return responses;
    }
    //Get game session by Id
    public async Task<GameSessionModel.Response> GetGameSessionByIdAsync(int id)
    {
        GameSession? gameSession = await _db.GameSessions.FirstOrDefaultAsync(g => g.Id == id);
        if (gameSession == null)
            throw new GameSessionServiceFailureException($"Game Session with ID {id} is not found");
        var response = ModelConverter.ConvertGameSessionResponse(gameSession);
        return response;
    }

    //create game session
    public async Task<GameSessionModel.Response> CreateGameSessionAsync(GameSessionModel.CreateRequest createRequest)
    {
        //using var transaction = _db.BeginSchedulingTransaction();

        if (createRequest == null)
            throw new GameSessionServiceFailureException("Body must be defined");

        if (!createRequest.ConsoleId.HasValue)
            throw new GameSessionServiceFailureException("Must define a seat or game console for this session.");

        //check console
        var reqConsole = _db.GameConsoles
            .Include(g => g.Category)
            .FirstOrDefault(g =>
                g.Id == createRequest.ConsoleId.Value &&
                g.CurrentStatus.ToLower() == "available" &&
                g.IsDeleted == false
             );

        if (reqConsole == null)
            throw new GameSessionServiceFailureException($"Console with Id {createRequest.ConsoleId.Value} is currently unavailabe.");

        //check time interval
        if (!createRequest.StartTime.HasValue || !createRequest.EndTime.HasValue)
            throw new GameSessionServiceFailureException("Time interval must be defined.");

        if (createRequest.StartTime.Value >= createRequest.EndTime.Value)
            throw new GameSessionServiceFailureException("EndTime should not come first.");

        //check if the time interval is within the business hour range ( 9 AM to 5 PM )
        DateTime businessStartTime = DateTime.Now.Date.AddHours(9);
        DateTime businessEndTime = DateTime.Now.Date.AddHours(17);
        if (businessStartTime > createRequest.StartTime.Value || businessEndTime < createRequest.EndTime.Value)
            throw new GameSessionServiceFailureException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");


        //check game ( allowed null )
        // note : this field can be null.later owner can add this.
        Game? reqGame = null;
        if (createRequest.GameId.HasValue)
        {
            reqGame = _db.Games.FirstOrDefault(game => game.Id == createRequest.GameId && game.IsDeleted == false);
            if (reqGame == null)
                throw new GameSessionServiceFailureException("Game is not found.");
            if (reqGame.AvailableStock <= 0)
                throw new GameSessionServiceFailureException("Game is currently out of stock.");

        }

        if (createRequest.BookingId.HasValue && createRequest.BookingId.Value <= 0)
            throw new GameSessionServiceFailureException("Invalid booking ID.");
        if (createRequest.PaidAmount < 0)
            throw new GameSessionServiceFailureException("Paid amount cannot be negative.");
        decimal paidAmount = decimal.Round(createRequest.PaidAmount, 2, MidpointRounding.AwayFromZero);
        if (paidAmount > 9999999999999999.99m)
            throw new GameSessionServiceFailureException("Paid amount exceeds the supported limit.");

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
                throw new GameSessionServiceFailureException($"Booking with Id {createRequest.BookingId} doesn't exist or is already cancelled   or completed");

            if (createRequest.ConsoleId != reqBooking.ConsoleId)
                throw new GameSessionServiceFailureException($"Booking with Id {createRequest.BookingId} didn't register game console ( {reqConsole.ConsoleNumber} )");

            //check if costumer arrived earlier than book starttime.Owner will ask them to wait.
            if (reqBooking.StartTime - createRequest.StartTime.Value > TimeSpan.FromMinutes(5))
                throw new GameSessionServiceFailureException($"Current session startTime is earlier than booked startTime.");

            //check if costumer arrived after the endTime.
            if (createRequest.StartTime.Value >= reqBooking.EndTime)
                throw new GameSessionServiceFailureException($"This session is  already expire");

            //check totalAmount vs depositAmount
            var totalPaidAmount = paidAmount + reqBooking.DepositAmount;
            if (totalPaidAmount < reqBooking.TotalAmount)
                throw new GameSessionServiceFailureException($"Insufficent amount.Required amount is {reqBooking.TotalAmount - totalPaidAmount}mmk.");

            if (totalPaidAmount > reqBooking.TotalAmount)
                throw new GameSessionServiceFailureException($"Exceeded amount {totalPaidAmount - reqBooking.TotalAmount}");

            isBooking = true;
            totalAmount = reqBooking.TotalAmount;
            //update booking if this transaction success.
            reqBooking.BookingStatus = "Completed";
            reqBooking.UpdatedAt = DateTime.Now;

            paidAmount = totalPaidAmount;
            createRequest.EndTime = reqBooking.EndTime;// to make sure the booking endtime is the same. 

        }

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
                session.IsDeleted == false

            );
        //note : is this seat has session ? , if it is booking, is there overlapbooking ?
        if (isSessionExist || isBookingExist)
            throw new GameSessionServiceFailureException($"Cannot create session due to conflict with bookings or sessions");

        //calculate totalhours and total amount for both type of customer
        TimeSpan sessionDuration = createRequest.EndTime.Value - createRequest.StartTime.Value;
        decimal totalHours = (decimal)sessionDuration.TotalHours;
        totalHours = decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero);
        if ( totalHours > 99.99m)
            throw new GameSessionServiceFailureException("Duration exceeds the supported 99.99 hours.");

        if (!isBooking)
        {
            totalAmount = decimal.Round(reqConsole.Category.HourlyRate * totalHours, 2, MidpointRounding.AwayFromZero);
        }
        if (totalAmount > 9999999999999999.99m)
            throw new GameSessionServiceFailureException("Total amount exceeds the supported limit.");
        reqConsole.CurrentStatus = "Taken";
        
        //update stock number for taken game
        if (reqGame != null)
            reqGame.AvailableStock--;


        GameSession newGameSession = new GameSession
        {
            BookingId = createRequest.BookingId.HasValue ? createRequest.BookingId.Value : null,
            ConsoleId = createRequest.ConsoleId.Value,
            GameId = createRequest.GameId.HasValue ? createRequest.GameId.Value : null,
            TotalHours = totalHours,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            StartTime = createRequest.StartTime.Value,
            EndTime = createRequest.EndTime.Value,
            IsDeleted = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,


        };

        _db.GameSessions.Add(newGameSession);

        int status = await _db.SaveChangesAsync();
        //  transaction.Commit();
        if (status <= 0)
            throw new GameSessionServiceFailureException("Failed to create game session");

        return ModelConverter.ConvertGameSessionResponse(newGameSession);

    }
    public async Task<GameSessionModel.Response> UpdateGameSessionAsync(int id, GameSessionModel.UpdateRequest updateRequest)
    {
        // using var transaction = _db.BeginSchedulingTransaction();
        if (updateRequest == null)
            throw new GameSessionServiceFailureException("Must define a body");

        bool hasChanges = false;
        var targetSession = _db.GameSessions.FirstOrDefault(s => s.Id == id);

        if (targetSession == null)
            throw new GameSessionServiceFailureException($"Game session with Id {id} doesn't exist.");

        if (targetSession.IsDeleted)
            throw new GameSessionServiceFailureException("Cannot update a deleted game session.");

        // Update game with stock swap
        if (updateRequest.GameId.HasValue && updateRequest.GameId != targetSession.GameId)
        {
            var newGame = _db.Games.FirstOrDefault(g => g.Id == updateRequest.GameId.Value && g.IsDeleted == false);
            if (newGame == null)
                throw new GameSessionServiceFailureException("Game is not found.");

            if (newGame.AvailableStock <= 0)
                throw new GameSessionServiceFailureException($"'{newGame.Title}' is currently out of stock.");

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
                throw new GameSessionServiceFailureException("EndTime should not come first.");
            
            //check if the new interval is within the business hour range.
            DateTime businessStartTime = DateTime.Now.Date.AddHours(9);
            DateTime businessEndTime = DateTime.Now.Date.AddHours(17);

            if (businessStartTime > newStartTime || businessEndTime < newEndTime)
                throw new GameSessionServiceFailureException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");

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
                    session.IsDeleted == false
                );

            if (isBookingExist || isSessionExist)
                throw new GameSessionServiceFailureException($"Cannot update session time.Conflict with sessions and bookings.");

            targetSession.StartTime = newStartTime;
            targetSession.EndTime = newEndTime;

            // Recalculate duration, totalHours, and totalAmount
            TimeSpan duration = newEndTime - newStartTime;
            decimal totalHours = (decimal)duration.TotalHours;
            if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
                throw new GameSessionServiceFailureException("Duration exceeds the supported 99.99 hours.");

            decimal? hourlyRate = _db.GameConsoles
                .Include(c => c.Category)
                .FirstOrDefault(c => c.Id == targetSession.ConsoleId)?.Category?.HourlyRate ?? 0;

            if (!hourlyRate.HasValue)
                throw new GameSessionServiceFailureException("Invalid console category");

            targetSession.TotalHours = totalHours;
            decimal totalAmount = decimal.Round(totalHours * hourlyRate.Value, 2, MidpointRounding.AwayFromZero);
            if (totalAmount > 9999999999999999.99m)
                throw new GameSessionServiceFailureException("Total amount exceeds the supported limit.");
            targetSession.TotalAmount = totalAmount;
            hasChanges = true;
        }

        // Update PaidAmount
        if (updateRequest.PaidAmount.HasValue)
        {
            if (updateRequest.PaidAmount.Value < 0)
                throw new GameSessionServiceFailureException("Paid amount cannot be negative.");

            decimal paidAmount = decimal.Round(updateRequest.PaidAmount.Value, 2, MidpointRounding.AwayFromZero);
            if (paidAmount > targetSession.TotalAmount)
                throw new GameSessionServiceFailureException("Paid amount exceeds the actual total amount.");
            targetSession.PaidAmount = paidAmount;
            hasChanges = true;
        }

        if (!hasChanges)
            throw new GameSessionServiceFailureException("No changes provided.");

        targetSession.UpdatedAt = DateTime.Now;

        int saveStatus = await _db.SaveChangesAsync();
        //transaction.Commit();
        if (saveStatus <= 0)
            throw new GameSessionServiceFailureException("Failed to update game session");

        return ModelConverter.ConvertGameSessionResponse(targetSession);

    }
    public async Task<bool> DeleteGameSessionAsync(int id, bool isHardDelete = false)
    {
        //using var transaction = _db.BeginSchedulingTransaction();
        var targetSession = _db.GameSessions.FirstOrDefault(s => s.Id == id);
        if (targetSession == null)
            throw new GameSessionServiceFailureException($"Game session with Id {id} doesn't exist");

        if (!targetSession.IsDeleted)
        {
            if (targetSession.GameId.HasValue)
            {
                var game = _db.Games.FirstOrDefault(g => g.Id == targetSession.GameId.Value);
                if (game != null)
                    game.AvailableStock++;
            }
            var console = _db.GameConsoles.FirstOrDefault(c => c.Id == targetSession.ConsoleId);
            if (console != null && console.CurrentStatus.Equals("Taken", StringComparison.OrdinalIgnoreCase) && !_db.GameSessions.Any(s => s.Id != id && s.ConsoleId == targetSession.ConsoleId && !s.IsDeleted))
                console.CurrentStatus = "Available";
        }

        if (isHardDelete)
        {
            _db.GameSessions.Remove(targetSession);
        }
        else
        {
            targetSession.IsDeleted = true;
            targetSession.UpdatedAt = DateTime.Now;
        }

        int status = await _db.SaveChangesAsync();
        //transaction.Commit();
        if (status <= 0)
            throw new GameSessionServiceFailureException("Failed to delete game session");

        return true;

    }
}
public class GameSessionServiceFailureException : Exception
{
    public GameSessionServiceFailureException(string message) : base(message)
    {
    }
}
using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShop.Domain.Features.BookingFeature;

public class BookingService : IBookingService
{
    private readonly GameShopAppDbContext _db;

    public BookingService(GameShopAppDbContext gameShopAppDbContext)
    {
        _db = gameShopAppDbContext;
    }

    public async Task<List<BookingModel.Response>> GetAllBookingsAsync()
    {
        List<Booking> bookings = await _db.Bookings.ToListAsync();
        List<BookingModel.Response> responses = bookings.Select(ModelConverter.ToBookingResponse).ToList();
        return responses;
    }

    public async Task<BookingModel.Response> GetBookingByIdAsync(int id)
    {
        Booking? booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            throw new GameShopServiceException($"Booking with Id {id} doesn't exist", GameShopFailure.NotFound);

        var response = ModelConverter.ToBookingResponse(booking);
        return response;
    }

    public async Task<BookingModel.OverlapResponse> GetOverlapAsync(DateTime? reqStartTime,DateTime? reqEndTime)
    {
        if (!reqStartTime.HasValue || !reqEndTime.HasValue)
            throw new GameShopServiceException("StartTime and EndTime must be defined.");

        if (reqStartTime.Value >= reqEndTime.Value)
            throw new GameShopServiceException("Invalid time interval.");

        //find the conflict booking times between requested interval
        var overlappedBookings = await _db.Bookings
            .Where(booking =>
                   booking.StartTime < reqEndTime.Value &&
                   booking.EndTime > reqStartTime.Value &&
                   booking.BookingStatus.ToLower() != "completed" &&
                   booking.BookingStatus.ToLower() != "cancelled" &&
                   booking.IsDeleted == false
                   )
            .ToListAsync();

        var overlappedSessions = await _db.GameSessions
            .Where(session =>
                session.StartTime < reqEndTime.Value &&
                session.EndTime > reqStartTime.Value &&
                session.IsActive &&
                session.IsDeleted == false
            )
            .ToListAsync();

        var overlapBookingResponses = overlappedBookings.Select(ModelConverter.ToBookingResponse).ToList();
        var overlapSessionResponses = overlappedSessions.Select(ModelConverter.ToGameSessionResponse).ToList();
        var response = new BookingModel.OverlapResponse
        {
            ReqStartTime = reqStartTime,
            ReqEndTime = reqEndTime,
            OverlapBookings = overlapBookingResponses,
            OverlapSessions = overlapSessionResponses
        };

        return response;
    }

    public async Task<BookingModel.Response> CreateBookingAsync(BookingModel.CreateRequest createRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();

        if (createRequest == null)
            throw new GameShopServiceException("Must define a body");

        //join category to get hourlyRate
        var validConsole = _db.GameConsoles
            .Include(console => console.Category)
            .FirstOrDefault(g =>
                g.Id == createRequest.ConsoleId &&
                g.IsDeleted == false &&
                g.CurrentStatus.ToLower() != "unavailable"
            );

        if (validConsole == null)
            throw new GameShopServiceException($"Console with Id {createRequest.ConsoleId} doesn't exist. ");


        if (!string.Equals(validConsole.CurrentStatus, "Available", StringComparison.OrdinalIgnoreCase))
            throw new GameShopServiceException($"Console with Id {createRequest.ConsoleId} is not available.", GameShopFailure.Conflict);

        bool customerExists = await _db.Customers.AnyAsync(c => c.Id == createRequest.CustomerId && !c.IsDeleted);
        if (!customerExists)
            throw new GameShopServiceException($"Customer with Id {createRequest.CustomerId} doesn't exist.", GameShopFailure.NotFound);


        if (!createRequest.StartTime.HasValue)
            throw new GameShopServiceException("Start time must be defined");

        if (!createRequest.EndTime.HasValue)
            throw new GameShopServiceException("End time must be defined");

        //check realistic range
        if (createRequest.StartTime.Value >= createRequest.EndTime.Value)
            throw new GameShopServiceException("Invalid time interval.");

        //check if any conflict in time for both booking and session.
        //formula : A.StartTime < B.EndTime and A.EndTime > B.StartTime ( to check time overlapping between two interval)
        //note : the shop will be opened between 9AM to 5PM.
        DateTime businessStartTime = createRequest.StartTime.Value.Date.AddHours(9);
        DateTime businessEndTime = createRequest.StartTime.Value.Date.AddHours(17);
        if (businessStartTime > createRequest.StartTime.Value || businessEndTime < createRequest.EndTime.Value)
            throw new GameShopServiceException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");

        //check booking
        int existingbookingCount = _db.Bookings
            .Count(booking =>
                booking.ConsoleId == validConsole.Id &&
                booking.StartTime < createRequest.EndTime.Value &&
                booking.EndTime > createRequest.StartTime.Value &&

                booking.BookingStatus.ToLower() != "completed" &&
                booking.BookingStatus.ToLower() != "cancelled" &&
                booking.IsDeleted == false

                );

        //check sessions ( GameSession )
        int existingSessioncount = _db.GameSessions
            .Count(session =>
                session.ConsoleId == validConsole.Id &&
                session.Console.CurrentStatus.ToLower() == "taken" &&
                session.StartTime < createRequest.EndTime.Value &&
                session.EndTime > createRequest.StartTime.Value &&
                session.IsActive &&
                session.IsDeleted == false
                );

        if (existingbookingCount > 0 || existingSessioncount > 0)
            throw new GameShopServiceException($"Time schedule conflict with {existingSessioncount} Sessions and {existingbookingCount} Bookings.Try to adjust the time.", GameShopFailure.Conflict);

        //customer must pay atleast one session as deposit if they booking ( to make sure customer will arrive )
        //note : if customer paid valid desposit ammount,keep that seat for this booking.

        decimal depositAmount = decimal.Round(createRequest.DepositAmount, 2, MidpointRounding.AwayFromZero);
        string bookingStatus = "Pending";
        if (depositAmount >= validConsole.Category.HourlyRate)
        {
            bookingStatus = "Confirmed";
            //validConsole.CurrentStatus = "Taken";
        }


        TimeSpan duration = createRequest.EndTime.Value - createRequest.StartTime.Value;
        decimal totalHours = (decimal)duration.TotalHours;
        if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
            throw new GameShopServiceException("Duration exceeds the supported 99.99 hours.");
        decimal totalAmount = decimal.Round(totalHours * validConsole.Category.HourlyRate, 2, MidpointRounding.AwayFromZero);
        if (totalAmount > 9999999999999999.99m)
            throw new GameShopServiceException("Total amount exceeds the supported limit.");
        if (createRequest.DepositAmount < 0 || depositAmount > totalAmount)
            throw new GameShopServiceException("Deposit must be between zero and the total amount.");

        Booking newBooking = new Booking
        {
            ConsoleId = validConsole.Id,
            CustomerId = createRequest.CustomerId,
            StartTime = createRequest.StartTime.Value,
            EndTime = createRequest.EndTime.Value,
            DepositAmount = depositAmount,
            TotalHours = totalHours,
            TotalAmount = totalAmount,
            BookingStatus = bookingStatus,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            IsDeleted = false,

        };


        _db.Bookings.Add(newBooking);
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Couldn't create booking");

        await transaction.CommitAsync();

        return ModelConverter.ToBookingResponse(newBooking);

    }
    public async Task<BookingModel.Response> UpdateBookingAsync(int id, BookingModel.UpdateRequest updateRequest)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        if (updateRequest == null)
            throw new GameShopServiceException("Must define a body");

        bool hasChanges = false; //to track the validated changes.
        var targetBooking = _db.Bookings.FirstOrDefault(x => x.Id == id);

        if (targetBooking == null)
            throw new GameShopServiceException($"Booking with Id {id} is not found.");

        //block dead end state (cancelled and completed )
        if (targetBooking.BookingStatus.ToLower() == "completed" ||
             targetBooking.BookingStatus.ToLower() == "cancelled")

            throw new GameShopServiceException($"Booking is already {targetBooking.BookingStatus.ToLower()}.");


        //update customer
        if (updateRequest.CustomerId.HasValue)
        {
            bool customerExists = await _db.Customers.AnyAsync(c => c.Id == updateRequest.CustomerId.Value && !c.IsDeleted);
            if (!customerExists)
                throw new GameShopServiceException($"Customer with Id {updateRequest.CustomerId.Value} doesn't exist.", GameShopFailure.NotFound);

            targetBooking.CustomerId = updateRequest.CustomerId.Value;
            hasChanges = true;
        }

        //update booking status
        //note : pending -> booking only
        if (!string.IsNullOrWhiteSpace(updateRequest.BookingStatus))
        {
            //check valid enum first
            updateRequest.BookingStatus = updateRequest.BookingStatus.Trim();
            if (!IsValidBookingStatus(updateRequest.BookingStatus))
                throw new GameShopServiceException("Invalid booking status.");

            targetBooking.BookingStatus = updateRequest.BookingStatus;
            hasChanges = true;

        }

        //update deposite
        //note : BookingStatus in this line will only left Pending and Confirmed ( Cancelled is already blocked )
        // Minmum deposite value is price per hour ( hourlyRate )
        if (updateRequest.DepositAmount.HasValue)
        {
            decimal hourlyRate = _db.GameConsoles
                .Include(gc => gc.Category)
                .FirstOrDefault(x => x.Id == targetBooking.ConsoleId)?.Category?.HourlyRate ?? 0;

            decimal depositAmount = decimal.Round(updateRequest.DepositAmount.Value, 2, MidpointRounding.AwayFromZero);
            if (updateRequest.DepositAmount.Value < 0 || depositAmount < hourlyRate)
                throw new GameShopServiceException($"Minimum deposit is {hourlyRate}.");

            targetBooking.DepositAmount = depositAmount;
            hasChanges = true;

        }
        //update start and end time or schedule
        //note : customers always change their mind XD
        if (updateRequest.StartTime.HasValue || updateRequest.EndTime.HasValue)
        {
            updateRequest.StartTime ??= targetBooking.StartTime;
            updateRequest.EndTime ??= targetBooking.EndTime;
            if (updateRequest.StartTime.Value >= updateRequest.EndTime.Value)
                throw new GameShopServiceException("Invalid time interval.");

            //check if it is withing business hour range.
            DateTime businessStartTime = updateRequest.StartTime.Value.Date.AddHours(9);
            DateTime businessEndTime = updateRequest.StartTime.Value.Date.AddHours(17);
            if (businessStartTime > updateRequest.StartTime.Value || businessEndTime < updateRequest.EndTime.Value)
                throw new GameShopServiceException($"Requested time interval should be inside business hour range {businessStartTime.ToString("hh:mmtt")} to {businessEndTime.ToString("hh:mmtt")}");


            // find overlap booking for this console.
            int bookingOverlapCount = _db.Bookings
                .Count(booking =>
                    booking.Id != targetBooking.Id &&  //exclude itself
                    booking.StartTime < updateRequest.EndTime &&
                    booking.EndTime > updateRequest.StartTime &&
                    booking.ConsoleId == targetBooking.ConsoleId &&
                    booking.BookingStatus.ToLower() != "completed" &&
                    booking.BookingStatus.ToLower() != "cancelled" &&
                    booking.IsDeleted == false
                );
            int sessionCount = _db.GameSessions
                .Count(session =>
                    session.ConsoleId == targetBooking.ConsoleId &&
                    session.BookingId != targetBooking.Id &&
                    session.StartTime < updateRequest.EndTime &&
                    session.EndTime > updateRequest.StartTime &&
                    session.IsActive &&
                    session.IsDeleted == false

                );

            if (bookingOverlapCount > 0 || sessionCount > 0)
                throw new GameShopServiceException($"Cannot update booking time.{bookingOverlapCount} bookings and {sessionCount} sessions already booked.", GameShopFailure.Conflict);

            targetBooking.StartTime = updateRequest.StartTime.Value;
            targetBooking.EndTime = updateRequest.EndTime.Value;

            //Recalculate time and totalAmmount
            TimeSpan duration = updateRequest.EndTime.Value - updateRequest.StartTime.Value;
            decimal totalHours = (decimal)duration.TotalHours;
            if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
                throw new GameShopServiceException("Duration exceeds the supported 99.99 hours.");

            decimal? hourlyRate = _db.GameConsoles
                .Include(c => c.Category)
                .FirstOrDefault(c => c.Id == targetBooking.ConsoleId)?.Category?.HourlyRate;

            if (!hourlyRate.HasValue)
                throw new GameShopServiceException("Invalid console category", GameShopFailure.NotFound);

            decimal totalAmount = decimal.Round(totalHours * hourlyRate.Value, 2, MidpointRounding.AwayFromZero);
            if (totalAmount > 9999999999999999.99m)
                throw new GameShopServiceException("Total amount exceeds the supported limit.");

            //update totalhours and total amount
            targetBooking.TotalAmount = totalAmount;
            targetBooking.TotalHours = totalHours;
            hasChanges = true;
        }

        if (targetBooking.DepositAmount < 0 || targetBooking.DepositAmount > targetBooking.TotalAmount)
            throw new GameShopServiceException("Deposit must be between zero and the total amount.");

        if (hasChanges)
        {
            targetBooking.UpdatedAt = DateTime.Now;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Unable to update your request.");

        await transaction.CommitAsync();

        return ModelConverter.ToBookingResponse(targetBooking);


    }
    public async Task<bool> DeleteBookingAsync(int id, bool isHardDelete = false)
    {
        await using var transaction = await _db.BeginSchedulingTransactionAsync();
        var targetBooking = _db.Bookings.FirstOrDefault(b => b.Id == id);
        if (targetBooking == null)
            throw new GameShopServiceException($"Booking with Id {id} doesn't exist", GameShopFailure.NotFound);
        //block delete operation if childs exsit.
        bool isSessionExist = _db.GameSessions
            .Any(session =>
                session.BookingId == targetBooking.Id &&
                (isHardDelete || !session.IsDeleted));
        if (isSessionExist)
            throw new GameShopServiceException($"Booking with Id {id} has session records. Delete them first; hard deletion requires deleting all linked sessions.");
        //delete
        if (isHardDelete)
        {
            _db.Bookings.Remove(targetBooking);
        }
        else
            targetBooking.IsDeleted = true;
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Failed to delete booking");

        await transaction.CommitAsync();
        return true;
    }

    //helper functions
    // to check the valid type with enum
    private bool IsValidBookingStatus(string inputType)
    {
        List<BookingModel.StatusTypes> types = Enum.GetValues<BookingModel.StatusTypes>().ToList();
        bool isValid = types.Any(t => t.ToString().Equals(inputType, StringComparison.OrdinalIgnoreCase));

        return isValid;
    }
}

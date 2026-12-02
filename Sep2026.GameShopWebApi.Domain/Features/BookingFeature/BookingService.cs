using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sep2026.GameShopWebApi.Domain.Features.BookingFeature;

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
        List<BookingModel.Response> responses = bookings.Select(ModelConverter.ConvertBookingResponse).ToList();
        return responses;
    }

    public async Task<BookingModel.Response> GetBookingByIdAsync(int id)
    {
        Booking? booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            throw new BookingServiceFailureException($"Booking with ID {id} is not found");

        var response = ModelConverter.ConvertBookingResponse(booking);
        return response;
    }

    public async Task<BookingModel.OverlapResponse> GetOverlapAsync(DateTime? reqStartTime,DateTime? reqEndTime)
    {
        if (!reqStartTime.HasValue || !reqEndTime.HasValue)
            throw new BookingServiceFailureException("StartTime and EndTime must be defined.");

        if (reqStartTime.Value >= reqEndTime.Value)
            throw new BookingServiceFailureException("Invalid time interval.");

        //find the conflict booking times between requested interval
        var overlappedBookings = _db.Bookings
            .Where(booking =>
                   booking.StartTime < reqEndTime.Value &&
                   booking.EndTime > reqStartTime.Value &&
                   booking.BookingStatus.ToLower() != "completed" &&
                   booking.BookingStatus.ToLower() != "cancelled" &&
                   booking.IsDeleted == false
                   )
            .ToList();

        var overlappedSessions = _db.GameSessions
            .Where(session =>
                session.StartTime < reqEndTime.Value &&
                session.EndTime > reqStartTime.Value &&
                session.IsDeleted == false
            )
            .ToList();

        var overlapBookingResponses = overlappedBookings.Select(ModelConverter.ConvertBookingResponse).ToList();
        var overlapSessionResponses = overlappedSessions.Select(ModelConverter.ConvertGameSessionResponse).ToList();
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
        //using var transaction = _db.BeginSchedulingTransaction();

        if (createRequest == null)
            throw new BookingServiceFailureException("Must define a body");

        //join category to get hourlyRate
        var validConsole = _db.GameConsoles
            .Include(console => console.Category)
            .FirstOrDefault(g =>
                g.Id == createRequest.ConsoleId &&
                g.IsDeleted == false &&
                g.CurrentStatus.ToLower() != "unavailable"
            );

        if (validConsole == null)
            throw new BookingServiceFailureException($"Console with Id {createRequest.ConsoleId} doesn't exist. ");


        if (!string.Equals(validConsole.CurrentStatus, "Available", StringComparison.OrdinalIgnoreCase))
            throw new BookingServiceFailureException($"Console with Id {createRequest.ConsoleId} is not available.");

        if (string.IsNullOrEmpty(createRequest.CustomerPhone))
            throw new BookingServiceFailureException("Phone number is required");


        if (!createRequest.StartTime.HasValue)
            throw new BookingServiceFailureException("Start time must be defined");

        if (!createRequest.EndTime.HasValue)
            throw new BookingServiceFailureException("End time must be defined");
        
        //check realistic range
        if (createRequest.StartTime.Value >= createRequest.EndTime.Value)
            throw new BookingServiceFailureException("Invalid time interval.");

        //check if any conflict in time for both booking and session.
        //formula : A.StartTime < B.EndTime and A.EndTime > B.StartTime ( to check time overlapping between two interval)
        //note : the shop will be opened between 9AM to 5PM.
        DateTime bussinessStartTime = DateTime.Now.Date.AddHours(9); //9 AM
        DateTime bussinessEndTime = DateTime.Now.Date.AddHours(17); // 5 PM
        if (bussinessStartTime > createRequest.StartTime.Value || bussinessEndTime < createRequest.EndTime.Value)
            throw new BookingServiceFailureException($"Requested time interval should be inside business hour range {bussinessStartTime.ToString("hh:mmtt")} to {bussinessEndTime.ToString("hh:mmtt")}");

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
                session.StartTime < createRequest.EndTime.Value &&
                session.EndTime > createRequest.StartTime.Value &&
                session.IsDeleted == false
                );

        if (existingbookingCount > 0 || existingSessioncount > 0)
            throw new BookingServiceFailureException($"Time schedule conflict with {existingSessioncount} Sessions and {existingbookingCount} Bookings.Try to adjust the time.");

        if (string.IsNullOrEmpty(createRequest.CustomerName))
            createRequest.CustomerName = "Unknown";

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
            throw new BookingServiceFailureException("Duration exceeds the supported 99.99 hours.");
        decimal totalAmount = decimal.Round(totalHours * validConsole.Category.HourlyRate, 2, MidpointRounding.AwayFromZero);
        if (totalAmount > 9999999999999999.99m)
            throw new BookingServiceFailureException("Total amount exceeds the supported limit.");
        if (createRequest.DepositAmount < 0 || depositAmount > totalAmount)
            throw new BookingServiceFailureException("Deposit must be between zero and the total amount.");

        Booking newBooking = new Booking
        {
            ConsoleId = validConsole.Id,
            CustomerName = createRequest.CustomerName,
            CustomerPhone = createRequest.CustomerPhone,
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
            throw new BookingServiceFailureException("Failed to create new booking");

        //transaction.Commit();
        return ModelConverter.ConvertBookingResponse(newBooking);

    }
    public async Task<BookingModel.Response> UpdateBookingAsync(int id, BookingModel.UpdateRequest updateRequest)
    {
        // using var transaction = _db.BeginSchedulingTransaction();
        if (updateRequest == null)
            throw new BookingServiceFailureException("Must define a body");

        bool hasChanges = false; //to track the validated changes.
        var targetBooking = _db.Bookings.FirstOrDefault(x => x.Id == id);

        if (targetBooking == null)
            throw new BookingServiceFailureException($"Booking with Id {id} is not found.");

        //block dead end state (cancelled and completed )
        if (targetBooking.BookingStatus.ToLower() == "completed" ||
             targetBooking.BookingStatus.ToLower() == "cancelled")

            throw new BookingServiceFailureException($"Booking is already {targetBooking.BookingStatus.ToLower()}.");


        //update customerName
        if (!string.IsNullOrWhiteSpace(updateRequest.CustomerName))
        {
            targetBooking.CustomerName = updateRequest.CustomerName;
            hasChanges = true;
        }

        //update customer phone
        if (!string.IsNullOrWhiteSpace(updateRequest.CustomerPhone))
        {
            targetBooking.CustomerPhone = updateRequest.CustomerPhone.Trim();
            hasChanges = true;
        }

        //update booking status
        //note : pending -> booking only 
        if (!string.IsNullOrWhiteSpace(updateRequest.BookingStatus))
        {
            //check valid enum first
            updateRequest.BookingStatus = updateRequest.BookingStatus.Trim();
            if (!IsValidBookingStatus(updateRequest.BookingStatus))
                throw new BookingServiceFailureException("Invalid booking status.");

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
                throw new BookingServiceFailureException($"Minimum deposit is {hourlyRate}.");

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
                throw new BookingServiceFailureException("Invalid time interval.");
            
            //check if it is withing business hour range.
            DateTime bussinessStartTime = DateTime.Now.Date.AddHours(9); //9 AM
            DateTime bussinessEndTime = DateTime.Now.Date.AddHours(17); // 5 PM
            if (bussinessStartTime > updateRequest.StartTime.Value || bussinessEndTime < updateRequest.EndTime.Value)
                throw new BookingServiceFailureException($"Requested time interval should be inside business hour range {bussinessStartTime.ToString("hh:mmtt")} to {bussinessEndTime.ToString("hh:mmtt")}");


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
                    session.IsDeleted == false

                );

            if (bookingOverlapCount > 0 || sessionCount > 0)
                throw new BookingServiceFailureException($"Cannot update booking time.{bookingOverlapCount} bookings and {sessionCount} sessions already booked.");

            targetBooking.StartTime = updateRequest.StartTime.Value;
            targetBooking.EndTime = updateRequest.EndTime.Value;

            //Recalculate time and totalAmmount
            TimeSpan duration = updateRequest.EndTime.Value - updateRequest.StartTime.Value;
            decimal totalHours = (decimal)duration.TotalHours;
            if (decimal.Round(totalHours, 2, MidpointRounding.AwayFromZero) > 99.99m)
                throw new BookingServiceFailureException("Duration exceeds the supported 99.99 hours.");

            decimal? hourlyRate = _db.GameConsoles
                .Include(c => c.Category)
                .FirstOrDefault(c => c.Id == targetBooking.ConsoleId)?.Category?.HourlyRate ?? 0;

            if (!hourlyRate.HasValue)
                throw new BookingServiceFailureException("Invalid console category");

            decimal totalAmount = decimal.Round(totalHours * hourlyRate.Value, 2, MidpointRounding.AwayFromZero);
            if (totalAmount > 9999999999999999.99m)
                throw new BookingServiceFailureException("Total amount exceeds the supported limit.");

            //update totalhours and total amount 
            targetBooking.TotalAmount = totalAmount;
            targetBooking.TotalHours = totalHours;
            hasChanges = true;
        }

        if (targetBooking.DepositAmount < 0 || targetBooking.DepositAmount > targetBooking.TotalAmount)
            throw new BookingServiceFailureException("Deposit must be between zero and the total amount.");

        if (hasChanges)
        {
            targetBooking.UpdatedAt = DateTime.Now;
        }

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new BookingServiceFailureException("Failed to update booking");
        // transaction.Commit();

        return ModelConverter.ConvertBookingResponse(targetBooking);


    }
    public async Task<bool> DeleteBookingAsync(int id, bool isHardDelete = false)
    {
        // using var transaction = _db.BeginSchedulingTransaction();
        var targetBooking = _db.Bookings.FirstOrDefault(b => b.Id == id);
        if (targetBooking == null)
            throw new BookingServiceFailureException($"Booking with Id {id} is not found.");
        //block delete operation if childs exsit.
        bool isSessionExist = _db.GameSessions
            .Any(session =>
                session.BookingId == targetBooking.Id &&
                (isHardDelete || !session.IsDeleted));
        if (isSessionExist)
            throw new BookingServiceFailureException($"Booking with Id {id} having  game sessions.\nTry to delete or move them first.");
        //delete
        if (isHardDelete)
        {
            _db.Bookings.Remove(targetBooking);
        }
        else
            targetBooking.IsDeleted = true;
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new BookingServiceFailureException("Fail to delete booking");
        // transaction.Commit();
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
    //private bool IsBetweenBusinessHours(DateTime startTime, DateTime endTime)
    //{
    //    //note : DateTime is in 24 hours in default. start at midnight.
    //    DateTime businessStartTime = DateTime.Now.Date.AddHours(9); //9 AM
    //    DateTime businessEndTime = DateTime.Now.Date.AddHours(17); // 5 + 12 = 17 so this is 5 PM

    //    if (businessEndTime < endTime || businessStartTime > startTime)
    //        return false;
    //    return true;
    //}
}
public class BookingServiceFailureException : Exception
{
    public BookingServiceFailureException(string message) : base(message) { }
}

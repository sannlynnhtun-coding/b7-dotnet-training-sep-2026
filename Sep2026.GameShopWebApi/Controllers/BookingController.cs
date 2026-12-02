using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Domain.Features.BookingFeature;

namespace Sep2026.GameShopWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        //get all booking
        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }
        //fast check endpoint for onwer to check conflict so that owner doesn't have to look every booking (filter endpoint)
        [HttpGet("check")]
        public async Task<IActionResult> CheckBookings([FromQuery] DateTime? reqStartTime, [FromQuery] DateTime? reqEndTime)
        {
            try
            {
                var overlapResponse = await _bookingService.GetOverlapAsync(reqStartTime, reqEndTime);
                return Ok(overlapResponse);

            }
            catch (BookingServiceFailureException ex)
            {
                return BadRequest(ex.Message);

            }
        }

        //get by Id booking
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                return Ok(booking);
            }
            catch (BookingServiceFailureException ex)
            {
                return NotFound(ex.Message);
            }
        }

        //create booking
        [HttpPost]
        public async Task<IActionResult> CreateBooking(BookingModel.CreateRequest createRequest)
        {
            try
            {
                var booking = await _bookingService.CreateBookingAsync(createRequest);
                return Ok(booking);
            }
            catch (BookingServiceFailureException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //update booking 
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, BookingModel.UpdateRequest updateRequest)
        {
            try
            {
                var booking = await _bookingService.UpdateBookingAsync(id, updateRequest);
                return Ok(booking);
            }
            catch (BookingServiceFailureException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        //delete booking with soft delete support
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id, [FromQuery] bool isHardDelete = false)
        {
            try {
                await _bookingService.DeleteBookingAsync(id, isHardDelete);
                return Ok("Booking deleted successfully");
            }
            catch (BookingServiceFailureException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

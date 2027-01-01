using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.BookingFeature;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(CreateBookingRequest createRequest);
    Task<bool> DeleteBookingAsync(int id, bool isHardDelete = false);
    Task<List<BookingResponse>> GetAllBookingsAsync();
    Task<BookingResponse> GetBookingByIdAsync(int id);
    Task<BookingResponse> UpdateBookingAsync(int id, UpdateBookingRequest updateRequest);
    Task<BookingOverlapResponse> GetOverlapAsync(DateTime? reqStartTime, DateTime? reqEndTime);
}

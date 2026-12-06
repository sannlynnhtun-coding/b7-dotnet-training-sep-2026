using Sep2026.GameShopWebApi.Domain.Models;

namespace Sep2026.GameShopWebApi.Domain.Features.BookingFeature
{
    public interface IBookingService
    {
        Task<BookingModel.Response> CreateBookingAsync(BookingModel.CreateRequest createRequest);
        Task<bool> DeleteBookingAsync(int id, bool isHardDelete = false);
        Task<List<BookingModel.Response>> GetAllBookingsAsync();
        Task<BookingModel.Response> GetBookingByIdAsync(int id);
        Task<BookingModel.Response> UpdateBookingAsync(int id, BookingModel.UpdateRequest updateRequest);
        Task<BookingModel.OverlapResponse> GetOverlapAsync(DateTime? reqStartTime, DateTime? reqEndTime);
    }
}
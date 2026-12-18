using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.CustomerFeature;

public interface ICustomerService
{
    Task<List<CustomerModel.Response>> GetAllCustomersAsync();
    Task<CustomerModel.Response> GetCustomerByIdAsync(int id);
    Task<CustomerModel.BookingListResponse> GetCustomerBookingsAsync(int customerId);
    Task<CustomerModel.BookingListResponse> GetCustomerBookingByIdAsync(int customerId, int bookingId);
    Task<CustomerModel.GameSessionListResponse> GetCustomerGameSessionsAsync(int customerId);
    Task<CustomerModel.GameSessionListResponse> GetCustomerGameSessionByIdAsync(int customerId, int gameSessionId);
    Task<CustomerModel.Response> CreateCustomerAsync(CustomerModel.CreateRequest createRequest);
    Task<CustomerModel.Response> UpdateCustomerAsync(int id, CustomerModel.UpdateRequest updateRequest);
    Task<bool> DeleteCustomerAsync(int id, bool isHardDelete = false);
}

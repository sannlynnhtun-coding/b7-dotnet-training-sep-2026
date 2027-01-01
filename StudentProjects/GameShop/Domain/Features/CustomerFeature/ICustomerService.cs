using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.CustomerFeature;

public interface ICustomerService
{
    Task<List<CustomerResponse>> GetAllCustomersAsync();
    Task<CustomerResponse> GetCustomerByIdAsync(int id);
    Task<CustomerBookingListResponse> GetCustomerBookingsAsync(int customerId);
    Task<CustomerBookingListResponse> GetCustomerBookingByIdAsync(int customerId, int bookingId);
    Task<CustomerGameSessionListResponse> GetCustomerGameSessionsAsync(int customerId);
    Task<CustomerGameSessionListResponse> GetCustomerGameSessionByIdAsync(int customerId, int gameSessionId);
    Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest createRequest);
    Task<CustomerResponse> UpdateCustomerAsync(int id, UpdateCustomerRequest updateRequest);
    Task<bool> DeleteCustomerAsync(int id, bool isHardDelete = false);
}

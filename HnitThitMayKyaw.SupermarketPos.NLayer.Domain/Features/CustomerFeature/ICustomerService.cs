namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.CustomerFeature;

public interface ICustomerService
{
    Task<List<CustomerResponseModel>> GetAllAsync();
    Task<CustomerResponseModel?> GetByIdAsync(int id);
    Task<CustomerResponseModel?> CreateAsync(CustomerRequestModel request);
    Task<CustomerResponseModel?> UpdateAsync(int id, CustomerRequestModel request);
    Task<CustomerResponseModel?> DeleteAsync(int id);
}
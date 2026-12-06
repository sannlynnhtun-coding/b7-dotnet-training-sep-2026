
namespace MT.InventoryManagement.NLayer.Domain.Features.SupplierFeature;

public interface ISupplierService
{
    Task<List<SupplierResponse>> GetAllAsync();
    Task<SupplierResponse?> GetByIdAsync(int id);
    Task<SupplierResponse> CreateAsync(SupplierRequest request);
    Task<SupplierResponse?> UpdateAsync(int id, SupplierRequest request);
    Task<bool> DeleteAsync(int id);
}
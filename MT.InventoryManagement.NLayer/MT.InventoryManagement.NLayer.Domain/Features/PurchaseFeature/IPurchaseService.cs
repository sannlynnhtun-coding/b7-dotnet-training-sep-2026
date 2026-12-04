
namespace MT.InventoryManagement.NLayer.Domain.Features.PurchaseFeature;

public interface IPurchaseService
{
    Task<List<PurchaseResponse>> GetAllAsync();
    Task<PurchaseResponse?> GetByIdAsync(int id);
    Task<PurchaseResponse?> CreateAsync(PurchaseRequest request);
}
namespace MT.InventoryManagement.NLayer.Domain.Features.SaleFeature;

public interface ISaleService
{
    Task<List<SaleResponse>> GetAllAsync();
    Task<SaleResponse?> GetByIdAsync(int id);
    Task<SaleResponse?> CreateAsync(SaleRequest request);
}
namespace MT.InventoryManagement.NLayer.Domain.Features.StockTransactionFeature;

public interface IStockTransactionService
{
    Task<List<StockTransactionResponse>> GetAllAsync();
    Task<StockTransactionResponse?> GetByIdAsync(int id);
    Task<List<StockTransactionResponse>> GetByProductIdAsync(int productId);
    Task<List<StockTransactionResponse>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
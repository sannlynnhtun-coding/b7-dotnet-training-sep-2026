using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

namespace MT.InventoryManagement.NLayer.Domain.Features.StockTransactionFeature;

public class StockTransactionService : IStockTransactionService
{
    private readonly AppDbContext _db;

    public StockTransactionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<StockTransactionResponse>> GetAllAsync()
    {
        List<StockTransactionResponse> lst = await _db.StockTransactions
            .AsNoTracking()
            .OrderByDescending(x => x.TransactionId)
            .Select(x => new StockTransactionResponse
            {
                TransactionId = x.TransactionId,
                ProductId = x.ProductId,
                ProductName = x.Product.ProductName,
                Sku = x.Product.Sku,
                TransactionType = x.TransactionType,
                Quantity = x.Quantity,
                PurchaseId = x.PurchaseId,
                SaleId = x.SaleId,
                TransactionDate = x.TransactionDate,
                Remarks = x.Remarks,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return lst;
    }

    public async Task<StockTransactionResponse?> GetByIdAsync(int id)
    {
        StockTransactionResponse? item = await _db.StockTransactions
            .AsNoTracking()
            .Where(x => x.TransactionId == id)
            .Select(x => new StockTransactionResponse
            {
                TransactionId = x.TransactionId,
                ProductId = x.ProductId,
                ProductName = x.Product.ProductName,
                Sku = x.Product.Sku,
                TransactionType = x.TransactionType,
                Quantity = x.Quantity,
                PurchaseId = x.PurchaseId,
                SaleId = x.SaleId,
                TransactionDate = x.TransactionDate,
                Remarks = x.Remarks,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();

        return item;
    }

    public async Task<List<StockTransactionResponse>> GetByProductIdAsync(int productId)
    {
        List<StockTransactionResponse> lst = await _db.StockTransactions
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.TransactionId)
            .Select(x => new StockTransactionResponse
            {
                TransactionId = x.TransactionId,
                ProductId = x.ProductId,
                ProductName = x.Product.ProductName,
                Sku = x.Product.Sku,
                TransactionType = x.TransactionType,
                Quantity = x.Quantity,
                PurchaseId = x.PurchaseId,
                SaleId = x.SaleId,
                TransactionDate = x.TransactionDate,
                Remarks = x.Remarks,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return lst;
    }

    public async Task<List<StockTransactionResponse>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        DateTime start = startDate.Date;
        DateTime endExclusive = endDate.Date.AddDays(1);

        List<StockTransactionResponse> lst = await _db.StockTransactions
            .AsNoTracking()
            .Where(x => x.TransactionDate >= start && x.TransactionDate < endExclusive)
            .OrderByDescending(x => x.TransactionId)
            .Select(x => new StockTransactionResponse
            {
                TransactionId = x.TransactionId,
                ProductId = x.ProductId,
                ProductName = x.Product.ProductName,
                Sku = x.Product.Sku,
                TransactionType = x.TransactionType,
                Quantity = x.Quantity,
                PurchaseId = x.PurchaseId,
                SaleId = x.SaleId,
                TransactionDate = x.TransactionDate,
                Remarks = x.Remarks,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return lst;
    }
}
using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

namespace MT.InventoryManagement.NLayer.Domain.Features.SaleFeature;

public class SaleService : ISaleService
{
    private readonly AppDbContext _db;

    public SaleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SaleResponse>> GetAllAsync()
    {
        List<SaleResponse> lst = await _db.Sales
            .AsNoTracking()
            .OrderByDescending(x => x.SaleId)
            .Select(x => new SaleResponse
            {
                SaleId = x.SaleId,
                SaleDate = x.SaleDate,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.SaleDetails.Select(d => new SaleDetailResponse
                {
                    SaleDetailId = d.SaleDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    Sku = d.Product.Sku,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    SubTotal = d.SubTotal
                }).ToList()
            })
            .ToListAsync();

        return lst;
    }

    public async Task<SaleResponse?> GetByIdAsync(int id)
    {
        SaleResponse? item = await _db.Sales
            .AsNoTracking()
            .Where(x => x.SaleId == id)
            .Select(x => new SaleResponse
            {
                SaleId = x.SaleId,
                SaleDate = x.SaleDate,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.SaleDetails.Select(d => new SaleDetailResponse
                {
                    SaleDetailId = d.SaleDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    Sku = d.Product.Sku,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    SubTotal = d.SubTotal
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return item;
    }

    public async Task<SaleResponse?> CreateAsync(SaleRequest request)
    {
        #region Validate sale quantities

        if (request.Items == null || request.Items.Count == 0)
        {
            return null;
        }

        if (request.Items.Any(x => x.Quantity <= 0))
        {
            return null;
        }

        var quantities = request.Items
            .GroupBy(item => item.ProductId)
            .OrderBy(group => group.Key)
            .Select(group => new
            {
                ProductId = group.Key,
                Quantity = group.Sum(item => (long)item.Quantity)
            })
            .ToArray();

        if (quantities.Any(item => item.Quantity > int.MaxValue))
        {
            return null;
        }

        #endregion

        #region Subtract available stock atomically

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var now = DateTime.Now;

        // Sales and purchases acquire product write locks in the same order.
        foreach (var item in quantities)
        {
            int quantity = (int)item.Quantity;
            var productCount = await _db.Products
                .Where(product => product.ProductId == item.ProductId
                    && product.IsActive
                    && product.StockQuantity >= quantity)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(product => product.StockQuantity, product => product.StockQuantity - quantity)
                    .SetProperty(product => product.UpdatedAt, now));

            if (productCount == 0)
            {
                return null;
            }
        }

        #endregion

        #region Save the sale and its stock movements

        var productIds = quantities.Select(item => item.ProductId).ToArray();
        var prices = await _db.Products
            .Where(product => productIds.Contains(product.ProductId))
            .Select(product => new
            {
                product.ProductId,
                product.UnitPrice
            })
            .ToDictionaryAsync(product => product.ProductId, product => product.UnitPrice);

        var sale = new Sale
        {
            SaleDate = now,
            TotalAmount = request.Items.Sum(item => item.Quantity * prices[item.ProductId]),
            Status = "Completed",
            CreatedAt = now
        };

        _db.Sales.Add(sale);

        foreach (var item in request.Items)
        {
            var detail = new SaleDetail
            {
                Sale = sale,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = prices[item.ProductId],
                SubTotal = item.Quantity * prices[item.ProductId],
                CreatedAt = now
            };
            _db.SaleDetails.Add(detail);

            var stockTransaction = new StockTransaction
            {
                ProductId = item.ProductId,
                TransactionType = "OUT",
                Quantity = item.Quantity,
                Sale = sale,
                TransactionDate = now,
                Remarks = "Sold to customer",
                CreatedAt = now
            };
            _db.StockTransactions.Add(stockTransaction);
        }

        await _db.SaveChangesAsync();
        var response = await GetByIdAsync(sale.SaleId);
        if (response is null)
        {
            return null;
        }

        await transaction.CommitAsync();

        return response;

        #endregion
    }
}

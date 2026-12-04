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
        if (request.Items == null || request.Items.Count == 0)
        {
            return null;
        }

        if (request.Items.Any(x => x.Quantity <= 0))
        {
            return null;
        }

        var productIds = request.Items
            .Select(x => x.ProductId)
            .Distinct()
            .ToList();

        var products = await _db.Products
            .Where(x => productIds.Contains(x.ProductId) && x.IsActive)
            .ToListAsync();

        if (products.Count != productIds.Count)
        {
            return null;
        }

        // Check total requested quantity per product against current stock
        foreach (var group in request.Items.GroupBy(x => x.ProductId))
        {
            var product = products.First(x => x.ProductId == group.Key);
            int totalRequestedQty = group.Sum(x => x.Quantity);

            if (product.StockQuantity < totalRequestedQty)
            {
                return null;
            }
        }

        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var now = DateTime.Now;
            decimal totalAmount = 0;

            foreach (var item in request.Items)
            {
                var product = products.First(x => x.ProductId == item.ProductId);
                totalAmount += item.Quantity * product.UnitPrice;
            }

            var sale = new Sale
            {
                SaleDate = now,
                TotalAmount = totalAmount,
                Status = "Completed",
                CreatedAt = now
            };

            await _db.Sales.AddAsync(sale);
            await _db.SaveChangesAsync();

            foreach (var item in request.Items)
            {
                var product = products.First(x => x.ProductId == item.ProductId);

                var detail = new SaleDetail
                {
                    SaleId = sale.SaleId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice,
                    SubTotal = item.Quantity * product.UnitPrice,
                    CreatedAt = now
                };

                await _db.SaleDetails.AddAsync(detail);

                product.StockQuantity -= item.Quantity;
                product.UpdatedAt = now;

                var stockTransaction = new StockTransaction
                {
                    ProductId = item.ProductId,
                    TransactionType = "OUT",
                    Quantity = item.Quantity,
                    PurchaseId = null,
                    SaleId = sale.SaleId,
                    TransactionDate = now,
                    Remarks = "Sold to customer",
                    CreatedAt = now
                };

                await _db.StockTransactions.AddAsync(stockTransaction);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(sale.SaleId);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
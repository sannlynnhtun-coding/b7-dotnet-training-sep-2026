
using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

namespace MT.InventoryManagement.NLayer.Domain.Features.PurchaseFeature;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;

    public PurchaseService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<PurchaseResponse>> GetAllAsync()
    {
        List<PurchaseResponse> lst = await _db.Purchases
            .AsNoTracking()
            .OrderByDescending(x => x.PurchaseId)
            .Select(x => new PurchaseResponse
            {
                PurchaseId = x.PurchaseId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.SupplierName,
                PurchaseDate = x.PurchaseDate,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.PurchaseDetails.Select(d => new PurchaseDetailResponse
                {
                    PurchaseDetailId = d.PurchaseDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    Sku = d.Product.Sku,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost,
                    SubTotal = d.SubTotal
                }).ToList()
            })
            .ToListAsync();

        return lst;
    }

    public async Task<PurchaseResponse?> GetByIdAsync(int id)
    {
        PurchaseResponse? item = await _db.Purchases
            .AsNoTracking()
            .Where(x => x.PurchaseId == id)
            .Select(x => new PurchaseResponse
            {
                PurchaseId = x.PurchaseId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier.SupplierName,
                PurchaseDate = x.PurchaseDate,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                Items = x.PurchaseDetails.Select(d => new PurchaseDetailResponse
                {
                    PurchaseDetailId = d.PurchaseDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    Sku = d.Product.Sku,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost,
                    SubTotal = d.SubTotal
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return item;
    }

    public async Task<PurchaseResponse?> CreateAsync(PurchaseRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            return null;
        }

        if (request.Items.Any(x => x.Quantity <= 0 || x.UnitCost < 0))
        {
            return null;
        }

        bool supplierExists = await _db.Suppliers
            .AnyAsync(x => x.SupplierId == request.SupplierId && x.IsActive);

        if (!supplierExists)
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

        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            decimal totalAmount = request.Items.Sum(x => x.Quantity * x.UnitCost);
            var now = DateTime.Now;

            var purchase = new Purchase
            {
                SupplierId = request.SupplierId,
                PurchaseDate = now,
                TotalAmount = totalAmount,
                Status = "Completed",
                CreatedAt = now
            };

            await _db.Purchases.AddAsync(purchase);
            await _db.SaveChangesAsync();

            foreach (var item in request.Items)
            {
                var product = products.First(x => x.ProductId == item.ProductId);

                var detail = new PurchaseDetail
                {
                    PurchaseId = purchase.PurchaseId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitCost,
                    SubTotal = item.Quantity * item.UnitCost,
                    CreatedAt = now
                };

                await _db.PurchaseDetails.AddAsync(detail);

                product.StockQuantity += item.Quantity;
                product.UpdatedAt = now;

                var stockTransaction = new StockTransaction
                {
                    ProductId = item.ProductId,
                    TransactionType = "IN",
                    Quantity = item.Quantity,
                    PurchaseId = purchase.PurchaseId,
                    SaleId = null,
                    TransactionDate = now,
                    Remarks = "Stock received from supplier",
                    CreatedAt = now
                };

                await _db.StockTransactions.AddAsync(stockTransaction);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(purchase.PurchaseId);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
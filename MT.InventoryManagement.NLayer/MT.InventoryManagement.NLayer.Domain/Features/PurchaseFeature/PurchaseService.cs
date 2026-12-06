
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
        #region Validate purchase quantities

        if (request.Items == null || request.Items.Count == 0)
        {
            return null;
        }

        if (request.Items.Any(x => x.Quantity <= 0 || x.UnitCost < 0))
        {
            return null;
        }

        bool supplierExists = await _db.Suppliers
            .AnyAsync(supplier => supplier.SupplierId == request.SupplierId && supplier.IsActive);

        if (!supplierExists)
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

        #region Add received stock atomically

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var now = DateTime.Now;

        // Sales and purchases acquire product write locks in the same order.
        foreach (var item in quantities)
        {
            int quantity = (int)item.Quantity;
            var productCount = await _db.Products
                .Where(product => product.ProductId == item.ProductId
                    && product.IsActive
                    && product.StockQuantity <= int.MaxValue - quantity)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(product => product.StockQuantity, product => product.StockQuantity + quantity)
                    .SetProperty(product => product.UpdatedAt, now));

            if (productCount == 0)
            {
                return null;
            }
        }

        #endregion

        #region Save the purchase and its stock movements

        var purchase = new Purchase
        {
            SupplierId = request.SupplierId,
            PurchaseDate = now,
            TotalAmount = request.Items.Sum(item => item.Quantity * item.UnitCost),
            Status = "Completed",
            CreatedAt = now
        };

        _db.Purchases.Add(purchase);

        foreach (var item in request.Items)
        {
            var detail = new PurchaseDetail
            {
                Purchase = purchase,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                SubTotal = item.Quantity * item.UnitCost,
                CreatedAt = now
            };
            _db.PurchaseDetails.Add(detail);

            var stockTransaction = new StockTransaction
            {
                ProductId = item.ProductId,
                TransactionType = "IN",
                Quantity = item.Quantity,
                Purchase = purchase,
                TransactionDate = now,
                Remarks = "Stock received from supplier",
                CreatedAt = now
            };
            _db.StockTransactions.Add(stockTransaction);
        }

        await _db.SaveChangesAsync();
        var response = await GetByIdAsync(purchase.PurchaseId);
        if (response is null)
        {
            return null;
        }

        await transaction.CommitAsync();

        return response;

        #endregion
    }
}

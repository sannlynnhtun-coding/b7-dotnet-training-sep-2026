using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;
namespace MT.InventoryManagement.NLayer.Domain.Features.ProductFeature;

public class ProductService : IProductService
{
    public readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }


    public async Task<List<ProductResponse>> GetAllAsync()
    {
        List<ProductResponse> lst = await _db.Products
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.ProductId)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                MinimumStock = x.MinimumStock,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            }).ToListAsync();
        return lst;
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        ProductResponse? item = await _db.Products
            .AsNoTracking()
            .Where(x => x.ProductId == id && x.IsActive)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                MinimumStock = x.MinimumStock,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            }).FirstOrDefaultAsync();
        return item;
    }

    public async Task<ProductResponse?> CreateAsync(ProductRequest request)
    {
        if (request.UnitPrice < 0 || request.StockQuantity < 0 || request.MinimumStock < 0)
        {
            return null;
        }
        bool categoryExists = await _db.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId && x.IsActive);
        if (!categoryExists)
        {
            return null;
        }
        var sku = request.Sku.Trim();
        bool skuExists = await _db.Products
            .AnyAsync(x => x.Sku == sku);
        if (skuExists)
        {
            return null;
        }
        var entity = new Product
        {
            ProductName = request.ProductName.Trim(),
            Sku = sku,
            CategoryId = request.CategoryId,
            UnitPrice = request.UnitPrice,
            StockQuantity = request.StockQuantity,
            MinimumStock = request.MinimumStock,
            IsActive = true,
            CreatedAt = DateTime.Now
        };
        await _db.Products.AddAsync(entity);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(entity.ProductId);
    }

    public async Task<ProductResponse?> UpdateAsync(int id, ProductRequest request)
    {
        #region Validate the product and its references

        if (request.UnitPrice < 0 || request.StockQuantity < 0 || request.MinimumStock < 0)
        {
            return null;
        }

        bool productExists = await _db.Products.AnyAsync(x => x.ProductId == id);
        if (!productExists)
        {
            return null;
        }

        bool categoryExists = await _db.Categories
            .AnyAsync(x => x.CategoryId == request.CategoryId && x.IsActive);
        if (!categoryExists)
        {
            return null;
        }

        var sku = request.Sku.Trim();
        bool duplicateSku = await _db.Products
            .AnyAsync(x => x.Sku == sku && x.ProductId != id);
        if (duplicateSku)
        {
            return null;
        }

        #endregion

        #region Apply the requested absolute stock value

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var productName = request.ProductName.Trim();
        var now = DateTime.Now;

        // Write the absolute quantity even if it matched the stock before a purchase or sale.
        var productCount = await _db.Products
            .Where(product => product.ProductId == id)
            .ExecuteUpdateAsync(update => update
                .SetProperty(product => product.ProductName, productName)
                .SetProperty(product => product.Sku, sku)
                .SetProperty(product => product.CategoryId, request.CategoryId)
                .SetProperty(product => product.UnitPrice, request.UnitPrice)
                .SetProperty(product => product.StockQuantity, request.StockQuantity)
                .SetProperty(product => product.MinimumStock, request.MinimumStock)
                .SetProperty(product => product.UpdatedAt, now));

        if (productCount == 0)
        {
            return null;
        }

        var response = await GetByIdAsync(id);
        await transaction.CommitAsync();

        return response;

        #endregion
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Products
            .FirstOrDefaultAsync(x => x.ProductId == id);
        if (entity == null)
        {
            return false;
        }
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<List<ProductResponse>> SearchAsync(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return await GetAllAsync();
        }
        var term = keyword.Trim();
        List<ProductResponse> lst = await _db.Products
            .AsNoTracking()
            .Where(x => x.IsActive && (x.ProductName.Contains(term) || x.Sku.Contains(term)))
            .OrderBy(x => x.ProductId)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                MinimumStock = x.MinimumStock,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();
        return lst;
    }
    public async Task<List<ProductResponse>> GetLowStockAsync()
    {
        List<ProductResponse> lst = await _db.Products
            .AsNoTracking()
            .Where(x => x.IsActive && x.StockQuantity <= x.MinimumStock)
            .OrderBy(x => x.StockQuantity)
            .Select(x => new ProductResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Sku = x.Sku,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                UnitPrice = x.UnitPrice,
                StockQuantity = x.StockQuantity,
                MinimumStock = x.MinimumStock,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();
        return lst;
    }

}

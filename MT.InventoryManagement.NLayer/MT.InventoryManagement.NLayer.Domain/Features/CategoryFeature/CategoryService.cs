using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

namespace MT.InventoryManagement.NLayer.Domain.Features.CategoryFeature;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        List<CategoryResponse> lst = await _db.Categories
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.CategoryId)
            .Select(x => new CategoryResponse
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();
        return lst;
    }

    public async Task<CategoryResponse?> GetByIdAsync(int id)
    {
        CategoryResponse? item = await _db.Categories
            .AsNoTracking()
            .Where(x => x.CategoryId == id)
            .Select(x => new CategoryResponse
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();
        return item;
    }


    public async Task<CategoryResponse?> CreateAsync(CategoryRequest request)
    {
        var name = request.CategoryName.Trim();
        bool exists = await _db.Categories
            .AnyAsync(x => x.CategoryName == name);
        if (exists)
        {
            return null;
        }
        var entity = new Category
        {
            CategoryName = name,
            Description = request.Description?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.Now
        };
        await _db.Categories.AddAsync(entity);
        await _db.SaveChangesAsync();
        return new CategoryResponse
        {
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            Description = entity.Description,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }


    public async Task<CategoryResponse?> UpdateAsync(int id, CategoryRequest request)
    {
        var entity = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id);
        if (entity == null)
        {
            return null;
        }
        entity.CategoryName = request.CategoryName.Trim();
        entity.Description = request.Description?.Trim();
        entity.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return new CategoryResponse
        {
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            Description = entity.Description,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }



    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id);
        if (entity == null)
        {
            return false;
        }
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }

}

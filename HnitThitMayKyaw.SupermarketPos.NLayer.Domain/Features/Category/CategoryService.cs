
using HnitThitMayKyaw.SupermarketPos.NLayer.DataAccess.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.Category;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<CreateCategoryResponseModel>> GetAllAsync()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .Where(x => !x.DeleteFlag)
            .Select(x => new CreateCategoryResponseModel
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                DeleteFlag = x.DeleteFlag,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();

        return categories;
    }
    public async Task<CreateCategoryResponseModel?> GetByIdAsync(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Where(x => x.CategoryId == id && !x.DeleteFlag)
            .Select(x => new CreateCategoryResponseModel
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description,
                DeleteFlag = x.DeleteFlag,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();

        return category;
    }
    public async Task<CreateCategoryResponseModel> CreateAsync(
        CreateCategoryRequestModel request)
    {
        var category = new DataAccess.AppDbContextModels.Category
        {
            CategoryName = request.CategoryName,
            Description = request.Description,
            DeleteFlag = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _db.Categories.AddAsync(category);
        await _db.SaveChangesAsync();

        return new CreateCategoryResponseModel
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            DeleteFlag = category.DeleteFlag,
            CreatedAtUtc = category.CreatedAtUtc
        };
    }
    public async Task<CreateCategoryResponseModel?> UpdateAsync(
        int id,
        CreateCategoryRequestModel request)
    {
        var category = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id && !x.DeleteFlag);

        if (category == null)
        {
            return null;
        }

        category.CategoryName = request.CategoryName;
        category.Description = request.Description;

        await _db.SaveChangesAsync();

        return new CreateCategoryResponseModel
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            DeleteFlag = category.DeleteFlag,
            CreatedAtUtc = category.CreatedAtUtc
        };
    }
    public async Task<CreateCategoryResponseModel?> DeleteAsync(int id)
    {
        var category = await _db.Categories
            .FirstOrDefaultAsync(x => x.CategoryId == id && !x.DeleteFlag);

        if (category == null)
        {
            return null;
        }

        category.DeleteFlag = true;

        await _db.SaveChangesAsync();

        return new CreateCategoryResponseModel
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            DeleteFlag = category.DeleteFlag,
            CreatedAtUtc = category.CreatedAtUtc
        };
    }
}

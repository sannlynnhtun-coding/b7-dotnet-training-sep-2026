
using Microsoft.EntityFrameworkCore;
using MT.InventoryManagement.NLayer.DataAccess.AppDbContextModels;

namespace MT.InventoryManagement.NLayer.Domain.Features.SupplierFeature;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;

    public SupplierService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SupplierResponse>> GetAllAsync()
    {
        List<SupplierResponse> lst = await _db.Suppliers
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SupplierId)
            .Select(x => new SupplierResponse
            {
                SupplierId = x.SupplierId,
                SupplierName = x.SupplierName,
                ContactPerson = x.ContactPerson,
                Phone = x.Phone,
                Email = x.Email,
                Address = x.Address,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return lst;
    }

    public async Task<SupplierResponse?> GetByIdAsync(int id)
    {
        SupplierResponse? item = await _db.Suppliers
            .AsNoTracking()
            .Where(x => x.SupplierId == id)
            .Select(x => new SupplierResponse
            {
                SupplierId = x.SupplierId,
                SupplierName = x.SupplierName,
                ContactPerson = x.ContactPerson,
                Phone = x.Phone,
                Email = x.Email,
                Address = x.Address,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();

        return item;
    }

    public async Task<SupplierResponse> CreateAsync(SupplierRequest request)
    {
        var entity = new Supplier
        {
            SupplierName = request.SupplierName.Trim(),
            ContactPerson = request.ContactPerson?.Trim(),
            Phone = request.Phone?.Trim(),
            Email = request.Email?.Trim(),
            Address = request.Address?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        await _db.Suppliers.AddAsync(entity);
        await _db.SaveChangesAsync();

        return new SupplierResponse
        {
            SupplierId = entity.SupplierId,
            SupplierName = entity.SupplierName,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone,
            Email = entity.Email,
            Address = entity.Address,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public async Task<SupplierResponse?> UpdateAsync(int id, SupplierRequest request)
    {
        var entity = await _db.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == id);

        if (entity == null)
        {
            return null;
        }

        entity.SupplierName = request.SupplierName.Trim();
        entity.ContactPerson = request.ContactPerson?.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Email = request.Email?.Trim();
        entity.Address = request.Address?.Trim();
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new SupplierResponse
        {
            SupplierId = entity.SupplierId,
            SupplierName = entity.SupplierName,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone,
            Email = entity.Email,
            Address = entity.Address,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Suppliers
            .FirstOrDefaultAsync(x => x.SupplierId == id);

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
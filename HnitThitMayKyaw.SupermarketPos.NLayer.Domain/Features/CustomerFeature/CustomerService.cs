using HnitThitMayKyaw.SupermarketPos.NLayer.DataAccess.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.CustomerFeature;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<CustomerResponseModel>> GetAllAsync()
    {
        var customers = await _db.Customers
            .AsNoTracking()
            .Where(x => x.DeleteFlag == false)
            .Select(x => new CustomerResponseModel
            {
                CustomerId = x.CustomerId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                DeleteFlag = x.DeleteFlag,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();

        return customers;
    }

    public async Task<CustomerResponseModel?> GetByIdAsync(int id)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Where(x => x.CustomerId == id && x.DeleteFlag == false)
            .Select(x => new CustomerResponseModel
            {
                CustomerId = x.CustomerId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                DeleteFlag = false,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();

        return customer;
    }

    public async Task<CustomerResponseModel?> CreateAsync(CustomerRequestModel request)
    {
        var customer = new Customer()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            DeleteFlag = false,
            CreatedAtUtc = DateTime.UtcNow,
        };
        await _db.Customers.AddAsync(customer);
        await _db.SaveChangesAsync();
        var response = new CustomerResponseModel()
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email,
            DeleteFlag = customer.DeleteFlag,
            CreatedAtUtc = customer.CreatedAtUtc
        };
        return response;
    }

    public async Task<CustomerResponseModel?> UpdateAsync(int id, CustomerRequestModel request)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(x => x.CustomerId == id && !x.DeleteFlag);

        if (customer == null)
        {
            return null;
        }

        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.Phone = request.Phone;
        customer.Email = request.Email;

        await _db.SaveChangesAsync();

        return new CustomerResponseModel
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email,
            DeleteFlag = customer.DeleteFlag,
            CreatedAtUtc = customer.CreatedAtUtc
        };
    }

    public async Task<CustomerResponseModel?> DeleteAsync(int id)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(x => x.CustomerId == id && !x.DeleteFlag);

        if (customer == null)
        {
            return null;
        }

        customer.DeleteFlag = true;

        await _db.SaveChangesAsync();

        var response = new CustomerResponseModel()
        {
            CustomerId = customer.CustomerId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email,
            DeleteFlag = customer.DeleteFlag,
            CreatedAtUtc = customer.CreatedAtUtc
        };
        return response;
    }
}
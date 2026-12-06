using HnitThitMayKyaw.SupermarketPos.NLayer.DataAccess.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.EmployeeFeature;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<EmployeeResponseModel>> GetEmployeeList()
    {
        var lst = await _db.Employees
            .AsNoTracking()
            .Where(x=> x.DeleteFlag != true)
            .Select(x => new EmployeeResponseModel()
            {
                EmployeeId = x.EmployeeId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();
        return lst;
    }

    public async Task<EmployeeResponseModel?> GetEmoployeeById(int id)
    {
        var employee = await _db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EmployeeId == id && x.DeleteFlag != true);
        if (employee == null)
        {
            return null;
        }

        var response = new EmployeeResponseModel()
        {
            EmployeeId = employee.EmployeeId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Phone = employee.Phone,
            CreatedAtUtc = employee.CreatedAtUtc
        };
        return response;
    }

    public async Task<EmployeeResponseModel> CreateEmployee(EmployeeRequestModel requestModel)
    {
        var employee = new Employee()
        {
            FirstName = requestModel.FirstName,
            LastName = requestModel.LastName,
            Phone = requestModel.Phone,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _db.Employees.AddAsync(employee);
        await _db.SaveChangesAsync();
        var response = new EmployeeResponseModel()
        {
            EmployeeId = employee.EmployeeId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Phone = employee.Phone,
            CreatedAtUtc = employee.CreatedAtUtc
        };
        return response;
    }

    public async Task<EmployeeResponseModel?> UpdateEmployee(EmployeeRequestModel requestModel, int id)
    {
        var employee = await _db.Employees
            .FirstOrDefaultAsync(x => x.EmployeeId == id && x.DeleteFlag != true);
        if (employee == null)
        {
            return null;
        }
        employee.FirstName = requestModel.FirstName;
        employee.LastName = requestModel.LastName;
        employee.Phone = requestModel.Phone;
        await _db.SaveChangesAsync();

        var response = new EmployeeResponseModel()
        {
            EmployeeId = employee.EmployeeId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Phone = employee.Phone,
        };
        return response;
    }

    public async Task<EmployeeResponseModel?> DeleteEmployee(int id)
    {
        var employee = _db.Employees
            .FirstOrDefault(x => x.EmployeeId == id && x.DeleteFlag != true);
        if (employee == null)
        {
            return null;
        }

        employee.DeleteFlag = true;
        await _db.SaveChangesAsync();
        var response = new EmployeeResponseModel()
        {
            EmployeeId = employee.EmployeeId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Phone = employee.Phone,
        };
        return response;
    }
}
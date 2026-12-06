namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.EmployeeFeature;

public interface IEmployeeService
{
    Task<List<EmployeeResponseModel>> GetEmployeeList();
    Task<EmployeeResponseModel?> GetEmoployeeById(int id);
    Task<EmployeeResponseModel> CreateEmployee(EmployeeRequestModel requestModel);
    Task<EmployeeResponseModel?> UpdateEmployee(EmployeeRequestModel requestModel, int id);
    Task<EmployeeResponseModel?> DeleteEmployee(int id);
}
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public interface IExpenseService
{
    List<ExpenseResponseModel> Read(int? year, int? month, int? categoryId);
    ExpenseResponseModel? Edit(int id);
    string? Validate(ExpenseRequestModel requestModel);
    int Create(ExpenseRequestModel requestModel);
    int Update(int id, ExpenseRequestModel requestModel);
    int? Delete(int id);
}

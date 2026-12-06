using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public interface IBudgetService
{
    List<BudgetResponseModel> Read(int? year, int? month);
    BudgetResponseModel? Edit(int id);
    string? Validate(BudgetRequestModel requestModel);
    bool HasActiveBudget(int categoryId, int year, int month, int? excludeBudgetId = null);
    int Create(BudgetRequestModel requestModel);
    int Update(int id, BudgetRequestModel requestModel);
    int Delete(int id);
}
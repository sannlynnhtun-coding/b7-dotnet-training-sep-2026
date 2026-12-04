using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

// Contract: what a category service can do
public interface ICategoryService
{
    List<CategoryModel> Read();
    CategoryModel? Edit(int id);
    bool IsDuplicateName(string categoryName, int excludeId = 0);
    int CountActiveExpenses(int id);
    int Create(string categoryName);
    int Update(int id, string categoryName);
    int Delete(int id);
}
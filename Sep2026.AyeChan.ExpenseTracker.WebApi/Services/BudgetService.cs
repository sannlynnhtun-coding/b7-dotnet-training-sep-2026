using Sep2026.AyeChan.ExpenseTracker.Database.AppDbContextModels;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public class BudgetService : IBudgetService
{
    private readonly AppDbContext db;

    public BudgetService(AppDbContext db)
    {
        // AppDbContext is injected by DI (registered with AddDbContext in Program.cs)
        this.db = db;
    }

    public List<BudgetResponseModel> Read(int? year, int? month)
    {
        // Active budgets only (SQL is not executed yet)
        var query = db.TblBudgets.Where(x => x.DeleteFlag == false);

        // Optional month filter (controller already checked both values are given)
        if (year.HasValue && month.HasValue)
        {
            query = query.Where(x => x.BudgetYear == year.Value && x.BudgetMonth == month.Value);
        }

        // Project to response model (SQL runs at ToList)
        return query
            .OrderByDescending(x => x.BudgetYear)
            .ThenByDescending(x => x.BudgetMonth)
            .ThenBy(x => x.Category.CategoryName)
            .Select(x => new BudgetResponseModel
            {
                BudgetId = x.BudgetId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                BudgetYear = x.BudgetYear,
                BudgetMonth = x.BudgetMonth,
                Amount = x.Amount
            })
            .ToList();
    }

    public BudgetResponseModel? Edit(int id)
    {
        // Get one active budget by id
        return db.TblBudgets
            .Where(x => x.BudgetId == id && x.DeleteFlag == false)
            .Select(x => new BudgetResponseModel
            {
                BudgetId = x.BudgetId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                BudgetYear = x.BudgetYear,
                BudgetMonth = x.BudgetMonth,
                Amount = x.Amount
            })
            .FirstOrDefault();
    }

    // Input rules for Create and Update. Returns an error message, or null if valid.
    public string? Validate(BudgetRequestModel requestModel)
    {
        // Rule 1: Amount must be greater than 0
        if (requestModel.Amount <= 0)
        {
            return "Amount must be greater than 0.";
        }

        // Rule 2: Year and month must be valid (missing values in JSON become 0)
        if (requestModel.BudgetYear < 2000 || requestModel.BudgetYear > 2100)
        {
            return "Budget year must be between 2000 and 2100.";
        }

        if (requestModel.BudgetMonth < 1 || requestModel.BudgetMonth > 12)
        {
            return "Budget month must be between 1 and 12.";
        }

        // Rule 3: Category must exist and be active (checked last because it hits the database)
        bool categoryExists = db.TblCategories.Any(x => x.CategoryId == requestModel.CategoryId && x.DeleteFlag == false);
        if (!categoryExists)
        {
            return "Category not found.";
        }

        return null;
    }

    // True if another active budget exists for the same category and month
    public bool HasActiveBudget(int categoryId, int year, int month, int? excludeBudgetId = null)
    {
        return db.TblBudgets.Any(x => x.CategoryId == categoryId
                                   && x.BudgetYear == year
                                   && x.BudgetMonth == month
                                   && x.DeleteFlag == false
                                   && (excludeBudgetId == null || x.BudgetId != excludeBudgetId));
    }

    public int Create(BudgetRequestModel requestModel)
    {
        // Build new entity
        var budget = new TblBudget
        {
            CategoryId = requestModel.CategoryId,
            BudgetYear = requestModel.BudgetYear,
            BudgetMonth = requestModel.BudgetMonth,
            Amount = requestModel.Amount,
            DeleteFlag = false
        };

        // Insert
        db.TblBudgets.Add(budget);
        return db.SaveChanges();
    }

    public int Update(int id, BudgetRequestModel requestModel)
    {
        // Find the active budget
        var budget = db.TblBudgets.FirstOrDefault(x => x.BudgetId == id && x.DeleteFlag == false);
        if (budget is null)
        {
            return 0;
        }

        // Change properties (EF Core tracks these changes)
        budget.CategoryId = requestModel.CategoryId;
        budget.BudgetYear = requestModel.BudgetYear;
        budget.BudgetMonth = requestModel.BudgetMonth;
        budget.Amount = requestModel.Amount;

        // Save only the changed columns (0 if nothing changed)
        return db.SaveChanges();
    }

    public int Delete(int id)
    {
        // Find the active budget
        var budget = db.TblBudgets.FirstOrDefault(x => x.BudgetId == id && x.DeleteFlag == false);
        if (budget is null)
        {
            return 0;
        }

        // Soft delete
        budget.DeleteFlag = true;
        return db.SaveChanges();
    }
}
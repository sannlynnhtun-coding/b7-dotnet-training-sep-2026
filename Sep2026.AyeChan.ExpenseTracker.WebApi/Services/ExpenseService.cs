using Sep2026.AyeChan.ExpenseTracker.Database.AppDbContextModels;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext db;

    public ExpenseService(AppDbContext db)
    {
        // AppDbContext is injected by DI (registered with AddDbContext in Program.cs)
        this.db = db;
    }

    public List<ExpenseResponseModel> Read(int? year, int? month, int? categoryId)
    {
        // Active expenses only (SQL is not executed yet)
        var query = db.TblExpenses.Where(x => x.DeleteFlag == false);

        // Optional month filter (controller already checked year/month values)
        if (year.HasValue && month.HasValue)
        {
            var startDate = new DateTime(year.Value, month.Value, 1);
            var endDate = startDate.AddMonths(1);
            query = query.Where(x => x.ExpenseDate >= startDate && x.ExpenseDate < endDate);
        }

        // Optional category filter
        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        // Project to response model, newest first (SQL runs at ToList)
        return query
            .OrderByDescending(x => x.ExpenseDate)
            .Select(x => new ExpenseResponseModel
            {
                ExpenseId = x.ExpenseId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                Amount = x.Amount,
                ExpenseDate = x.ExpenseDate,
                Note = x.Note
            })
            .ToList();
    }

    public ExpenseResponseModel? Edit(int id)
    {
        // Get one active expense by id
        return db.TblExpenses
            .Where(x => x.ExpenseId == id && x.DeleteFlag == false)
            .Select(x => new ExpenseResponseModel
            {
                ExpenseId = x.ExpenseId,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.CategoryName,
                Amount = x.Amount,
                ExpenseDate = x.ExpenseDate,
                Note = x.Note
            })
            .FirstOrDefault();
    }

    // Shared business rules for Create and Update. Returns an error message, or null if valid.
    public string? Validate(ExpenseRequestModel requestModel)
    {
        // Rule 1: Amount must be greater than 0
        if (requestModel.Amount <= 0)
        {
            return "Amount must be greater than 0.";
        }

        // Rule 2: ExpenseDate is required (missing in JSON becomes 0001-01-01)
        if (requestModel.ExpenseDate == default)
        {
            return "Expense date is required.";
        }

        // Rule 3: ExpenseDate cannot be in the future
        if (requestModel.ExpenseDate.Date > DateTime.Today)
        {
            return "Expense date cannot be in the future.";
        }

        // Rule 4: Note max 200 characters
        if (requestModel.Note is not null && requestModel.Note.Trim().Length > 200)
        {
            return "Note must be 200 characters or less.";
        }

        // Rule 5: Category must exist and be active (checked last because it hits the database)
        bool categoryExists = db.TblCategories.Any(x => x.CategoryId == requestModel.CategoryId && x.DeleteFlag == false);
        if (!categoryExists)
        {
            return "Category not found.";
        }

        return null;
    }

    public int Create(ExpenseRequestModel requestModel)
    {
        // Build new entity
        var expense = new TblExpense
        {
            CategoryId = requestModel.CategoryId,
            Amount = requestModel.Amount,
            ExpenseDate = requestModel.ExpenseDate,
            Note = string.IsNullOrWhiteSpace(requestModel.Note) ? null : requestModel.Note.Trim(),
            DeleteFlag = false
        };

        // Insert
        db.TblExpenses.Add(expense);
        return db.SaveChanges();
    }

    public int Update(int id, ExpenseRequestModel requestModel)
    {
        // Find the active expense
        var expense = db.TblExpenses.FirstOrDefault(x => x.ExpenseId == id && x.DeleteFlag == false);
        if (expense is null)
        {
            return 0;
        }

        // Change properties (EF Core tracks these changes)
        expense.CategoryId = requestModel.CategoryId;
        expense.Amount = requestModel.Amount;
        expense.ExpenseDate = requestModel.ExpenseDate;
        expense.Note = string.IsNullOrWhiteSpace(requestModel.Note) ? null : requestModel.Note.Trim();

        // Save only the changed columns (0 if nothing changed)
        return db.SaveChanges();
    }

    public int? Delete(int id)
    {
        #region Find the active expense

        var expense = db.TblExpenses.FirstOrDefault(x => x.ExpenseId == id && x.DeleteFlag == false);

        if (expense is null)
        {
            return null;
        }

        #endregion

        #region Soft delete

        expense.DeleteFlag = true;

        return db.SaveChanges();

        #endregion
    }
}

using Microsoft.AspNetCore.Mvc;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Controllers;

// api/budgets
[Route("api/[controller]")]
[ApiController]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        // BudgetService is provided by dependency injection (registered in Program.cs)
        this.budgetService = budgetService;
    }

    // GET api/budgets
    // GET api/budgets?year=2026&month=11
    [HttpGet]
    public IActionResult Read(int? year, int? month)
    {
        // Validate query string: year and month must come together
        if ((year.HasValue || month.HasValue) && (!year.HasValue || !month.HasValue))
        {
            return BadRequest("Provide both year and month.");
        }

        var budgets = budgetService.Read(year, month);
        return Ok(budgets);
    }

    // GET api/budgets/1
    [HttpGet("{id}")]
    public IActionResult Detail(int id)
    {
        var budget = budgetService.Edit(id);

        // Null check
        if (budget is null)
        {
            return NotFound("No data found.");
        }

        return Ok(budget);
    }

    // POST api/budgets
    [HttpPost]
    public IActionResult Create(BudgetRequestModel requestModel)
    {
        // Check input rules (400)
        string? error = budgetService.Validate(requestModel);
        if (error is not null)
        {
            return BadRequest(error);
        }

        // Business rule: only one active budget per category per month (409)
        if (budgetService.HasActiveBudget(requestModel.CategoryId, requestModel.BudgetYear, requestModel.BudgetMonth))
        {
            return Conflict("An active budget already exists for this category and month.");
        }

        int result = budgetService.Create(requestModel);

        string message = result > 0 ? "Saving Successful." : "Saving Failed.";
        return result > 0 ? Ok(message) : BadRequest(message);
    }

    // PUT api/budgets/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, BudgetRequestModel requestModel)
    {
        // Check the budget exists first (404)
        if (budgetService.Edit(id) is null)
        {
            return NotFound("No data found.");
        }

        // Check input rules (400)
        string? error = budgetService.Validate(requestModel);
        if (error is not null)
        {
            return BadRequest(error);
        }

        // Business rule: exclude this budget itself from the duplicate check (409)
        if (budgetService.HasActiveBudget(requestModel.CategoryId, requestModel.BudgetYear, requestModel.BudgetMonth, id))
        {
            return Conflict("An active budget already exists for this category and month.");
        }

        int result = budgetService.Update(id, requestModel);

        string message = result > 0 ? "Updating Successful." : "No changes were made.";
        return Ok(message);
    }

    // DELETE api/budgets/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        // Check the budget exists first (404)
        if (budgetService.Edit(id) is null)
        {
            return NotFound("No data found.");
        }

        int result = budgetService.Delete(id);

        string message = result > 0 ? "Deleting Successful." : "Deleting Failed.";
        return result > 0 ? Ok(message) : BadRequest(message);
    }
}
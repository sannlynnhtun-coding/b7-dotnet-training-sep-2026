using Microsoft.AspNetCore.Mvc;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Controllers;

// api/expenses
[Route("api/[controller]")]
[ApiController]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        // ExpenseService is provided by dependency injection (registered in Program.cs)
        this.expenseService = expenseService;
    }

    // GET api/expenses
    // GET api/expenses?year=2026&month=11
    // GET api/expenses?categoryId=2
    // GET api/expenses?year=2026&month=11&categoryId=2
    [HttpGet]
    public IActionResult Read(int? year, int? month, int? categoryId)
    {
        // Validate query string: year and month must come together
        if (year.HasValue || month.HasValue)
        {
            if (!year.HasValue || !month.HasValue)
            {
                return BadRequest("Provide both year and month.");
            }

            if (year < 2000 || year > 2100 || month < 1 || month > 12)
            {
                return BadRequest("Invalid year or month.");
            }
        }

        var expenses = expenseService.Read(year, month, categoryId);
        return Ok(expenses);
    }

    // GET api/expenses/3
    [HttpGet("{id}")]
    public IActionResult Detail(int id)
    {
        var expense = expenseService.Edit(id);

        // Null check
        if (expense is null)
        {
            return NotFound("No data found.");
        }

        return Ok(expense);
    }

    // POST api/expenses
    [HttpPost]
    public IActionResult Create(ExpenseRequestModel requestModel)
    {
        // Check business rules
        string? error = expenseService.Validate(requestModel);
        if (error is not null)
        {
            return BadRequest(error);
        }

        int result = expenseService.Create(requestModel);

        string message = result > 0 ? "Saving Successful." : "Saving Failed.";
        return result > 0 ? Ok(message) : BadRequest(message);
    }

    // PUT api/expenses/3
    [HttpPut("{id}")]
    public IActionResult Update(int id, ExpenseRequestModel requestModel)
    {
        // Check the expense exists first
        if (expenseService.Edit(id) is null)
        {
            return NotFound("No data found.");
        }

        // Check business rules
        string? error = expenseService.Validate(requestModel);
        if (error is not null)
        {
            return BadRequest(error);
        }

        int result = expenseService.Update(id, requestModel);

        string message = result > 0 ? "Updating Successful." : "No changes were made.";
        return Ok(message);
    }

    // DELETE api/expenses/3
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        #region Delete the expense and check whether it existed

        var result = expenseService.Delete(id);

        if (result is null)
        {
            return NotFound("No data found.");
        }

        #endregion

        #region Report the save result

        string message = result > 0 ? "Deleting Successful." : "Deleting Failed.";

        return result > 0 ? Ok(message) : BadRequest(message);

        #endregion
    }
}

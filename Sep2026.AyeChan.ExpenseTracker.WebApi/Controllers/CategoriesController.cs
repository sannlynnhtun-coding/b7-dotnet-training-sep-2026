using Microsoft.AspNetCore.Mvc;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Controllers;

// api/categories
[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        // CategoryService is provided by dependency injection (registered in Program.cs)
        this.categoryService = categoryService;
    }

    // GET api/categories
    [HttpGet]
    public IActionResult Read()
    {
        var categories = categoryService.Read();
        return Ok(categories);
    }

    // GET api/categories/1
    [HttpGet("{id}")]
    public IActionResult Detail(int id)
    {
        var category = categoryService.Edit(id);

        // Null check
        if (category is null)
        {
            return NotFound("No data found.");
        }

        return Ok(category);
    }

    // POST api/categories
    [HttpPost]
    public IActionResult Create(CategoryRequestModel requestModel)
    {
        // Clean input once and reuse it
        var name = requestModel.CategoryName?.Trim() ?? string.Empty;

        // Validate input
        if (string.IsNullOrWhiteSpace(name) || name.Length > 50)
        {
            return BadRequest("Category name is required (max 50 characters).");
        }

        // Duplicate check
        if (categoryService.IsDuplicateName(name))
        {
            return Conflict("Category name already exists.");
        }

        int result = categoryService.Create(name);

        string message = result > 0 ? "Saving Successful." : "Saving Failed.";
        return result > 0 ? Ok(message) : BadRequest(message);
    }

    // PUT api/categories/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, CategoryRequestModel requestModel)
    {
        // Clean input once and reuse it
        var name = requestModel.CategoryName?.Trim() ?? string.Empty;

        // Validate input
        if (string.IsNullOrWhiteSpace(name) || name.Length > 50)
        {
            return BadRequest("Category name is required (max 50 characters).");
        }

        // Duplicate check: exclude the category being updated
        if (categoryService.IsDuplicateName(name, id))
        {
            return Conflict("Category name already exists.");
        }

        int result = categoryService.Update(id, name);

        string message = result > 0 ? "Updating Successful." : "Updating Failed.";
        return result > 0 ? Ok(message) : NotFound(message);
    }

    // DELETE api/categories/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        // Business rule: block delete if the category still has active expenses
        int expenseCount = categoryService.CountActiveExpenses(id);
        if (expenseCount > 0)
        {
            return Conflict($"Cannot delete: this category has {expenseCount} active expense(s).");
        }

        int result = categoryService.Delete(id);

        string message = result > 0 ? "Deleting Successful." : "Deleting Failed.";
        return result > 0 ? Ok(message) : NotFound(message);
    }
}
using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.CategoryFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _categoryService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _categoryService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound("Category not found");
        }
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryRequest request)
    {
        var response = await _categoryService.CreateAsync(request);
        if (response == null)
        {
            return BadRequest("Category name already exists.");
        }
        return CreatedAtAction(nameof(GetById), new { id = response.CategoryId }, response);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CategoryRequest request)
    {
        var response = await _categoryService.UpdateAsync(id, request);
        if (response == null)
        {
            return NotFound("Category not found.");
        }
        return Ok(response);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _categoryService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound("Category not found.");
        }
        return Ok("Category deactivated successfully.");
    }
}
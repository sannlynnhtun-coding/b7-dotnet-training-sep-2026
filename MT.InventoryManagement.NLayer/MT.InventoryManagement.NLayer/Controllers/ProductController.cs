using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.ProductFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    public readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
   public async Task<IActionResult> GetAll()
    {
        var response = await _productService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _productService.GetByIdAsync(id);
        if(response == null)
        {
            return NotFound("Product not found");
        }
        return Ok(response);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? keyword)
    {
        var response = await _productService.SearchAsync(keyword);
        return Ok(response);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var response = await _productService.GetLowStockAsync();
        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> Create(ProductRequest request)
    {
        var response = await _productService.CreateAsync(request);
        if (response == null)
        {
            return BadRequest("Invalid data, category not found, or SKU already exists.");
        }
        return CreatedAtAction(nameof(GetById), new { id = response.ProductId }, response);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        var response = await _productService.UpdateAsync(id, request);
        if (response == null)
        {
            return BadRequest("Product not found, invalid data, category not found, or duplicate SKU.");
        }
        return Ok(response);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _productService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound("Product not found.");
        }
        return Ok("Product deactivated successfully.");
    }

}

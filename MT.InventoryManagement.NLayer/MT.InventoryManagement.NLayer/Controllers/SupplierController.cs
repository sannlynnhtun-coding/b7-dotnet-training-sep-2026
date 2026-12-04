using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.SupplierFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _supplierService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _supplierService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound("Supplier not found.");
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SupplierRequest request)
    {
        var response = await _supplierService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.SupplierId }, response);
        //return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SupplierRequest request)
    {
        var response = await _supplierService.UpdateAsync(id, request);
        if (response == null)
        {
            return NotFound("Supplier not found.");
        }

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _supplierService.DeleteAsync(id);
        if (!isDeleted)
        {
            return NotFound("Supplier not found.");
        }

        return Ok("Supplier deactivated successfully.");
    }
}
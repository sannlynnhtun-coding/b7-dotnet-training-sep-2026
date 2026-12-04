using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.PurchaseFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _purchaseService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _purchaseService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound("Purchase not found.");
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PurchaseRequest request)
    {
        var response = await _purchaseService.CreateAsync(request);
        if (response == null)
        {
            return BadRequest("Invalid purchase request, supplier not found, or product not found.");
        }

        return CreatedAtAction(nameof(GetById), new { id = response.PurchaseId }, response);
    }
}
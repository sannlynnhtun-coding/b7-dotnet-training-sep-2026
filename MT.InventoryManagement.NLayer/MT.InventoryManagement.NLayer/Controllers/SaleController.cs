using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.SaleFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _saleService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _saleService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound("Sale not found.");
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaleRequest request)
    {
        var response = await _saleService.CreateAsync(request);
        if (response == null)
        {
            return BadRequest("Invalid sale request, product not found, or insufficient stock.");
        }

        return CreatedAtAction(nameof(GetById), new { id = response.SaleId }, response);
    }
}
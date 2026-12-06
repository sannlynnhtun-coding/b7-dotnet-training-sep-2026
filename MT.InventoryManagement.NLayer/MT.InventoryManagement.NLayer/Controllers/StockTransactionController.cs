using Microsoft.AspNetCore.Mvc;
using MT.InventoryManagement.NLayer.Domain.Features.StockTransactionFeature;

namespace MT.InventoryManagement.NLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StockTransactionController : ControllerBase
{
    private readonly IStockTransactionService _stockTransactionService;

    public StockTransactionController(IStockTransactionService stockTransactionService)
    {
        _stockTransactionService = stockTransactionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _stockTransactionService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _stockTransactionService.GetByIdAsync(id);
        if (response == null)
        {
            return NotFound("Stock transaction not found.");
        }

        return Ok(response);
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var response = await _stockTransactionService.GetByProductIdAsync(productId);
        return Ok(response);
    }

    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(DateTime startDate, DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
        {
            return BadRequest("startDate cannot be greater than endDate.");
        }

        var response = await _stockTransactionService.GetByDateRangeAsync(startDate, endDate);
        return Ok(response);
    }
}
using Microsoft.AspNetCore.Mvc;
using Sep2026.SwanHtetSoe.WalletShop.Domain.Features.SaleFeature.SaleReport;
using Sep2026.WalletShop.Domain.Models.Sales;
using Sep2026.WalletShop.Features.SaleFeature;

namespace Sep2026.SwanHtetSoe.WalletShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaleController : ControllerBase
{
    private readonly ISaleReportService _saleReportService;
    private readonly ISaleService       _saleService;

    public SaleController(ISaleReportService saleReportService, ISaleService saleService)
    {
        _saleReportService = saleReportService;
        _saleService       = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSales()
    {
        List<SaleDto> sales = await _saleReportService.GetSalesReport();
        return Ok(sales);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetMySales(int userId)
    {
        List<SaleDto> sales = await _saleService.GetMyPurchases(userId);
        return Ok(sales);
    }
}

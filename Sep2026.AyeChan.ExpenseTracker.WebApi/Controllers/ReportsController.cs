using Microsoft.AspNetCore.Mvc;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Controllers;

// api/reports
[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IReportService reportService;

    public ReportsController(IReportService reportService)
    {
        // ReportService is provided by dependency injection (registered in Program.cs)
        this.reportService = reportService;
    }

    // GET api/reports/monthly?year=2026&month=11
    [HttpGet("monthly")]
    public IActionResult Monthly(int year, int month)
    {
        // Validate input (missing values in the query string become 0)
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            return BadRequest("Invalid year or month.");
        }

        var report = reportService.Monthly(year, month);
        return Ok(report);
    }
}
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public interface IReportService
{
    MonthlyReportResponseModel Monthly(int year, int month);
}
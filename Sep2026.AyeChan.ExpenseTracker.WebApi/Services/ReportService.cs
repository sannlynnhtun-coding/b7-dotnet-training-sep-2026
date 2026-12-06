using Dapper;
using Microsoft.Data.SqlClient;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public class ReportService : IReportService
{
    private readonly string connectionString;

    public ReportService(IConfiguration configuration)
    {
        // IConfiguration is injected by DI; read connection string from appsettings.json
        connectionString = configuration.GetConnectionString("DbConnection")!;
    }

    public MonthlyReportResponseModel Monthly(int year, int month)
    {
        // Date range for the month: [startDate, endDate)
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        using var connection = new SqlConnection(connectionString);

        // Budget vs actual per active category
        string query = @"SELECT c.[CategoryId],
                                c.[CategoryName],
                                ISNULL(b.[Amount], 0) AS [BudgetAmount],
                                ISNULL(e.[SpentAmount], 0) AS [SpentAmount],
                                ISNULL(b.[Amount], 0) - ISNULL(e.[SpentAmount], 0) AS [RemainingAmount]
                         FROM [dbo].[Tbl_Category] c
                         LEFT JOIN (
                                SELECT [CategoryId], SUM([Amount]) AS [Amount]
                                FROM [dbo].[Tbl_Budget]
                                WHERE [BudgetYear] = @Year
                                  AND [BudgetMonth] = @Month
                                  AND [DeleteFlag] = 0
                                GROUP BY [CategoryId]
                         ) b ON b.[CategoryId] = c.[CategoryId]
                         LEFT JOIN (
                                SELECT [CategoryId], SUM([Amount]) AS [SpentAmount]
                                FROM [dbo].[Tbl_Expense]
                                WHERE [DeleteFlag] = 0
                                  AND [ExpenseDate] >= @StartDate
                                  AND [ExpenseDate] < @EndDate
                                GROUP BY [CategoryId]
                         ) e ON e.[CategoryId] = c.[CategoryId]
                         WHERE c.[DeleteFlag] = 0
                           AND (b.[CategoryId] IS NOT NULL OR e.[SpentAmount] IS NOT NULL)
                         ORDER BY c.[CategoryName]";

        var items = connection.Query<MonthlyReportItemModel>(query, new
        {
            Year = year,
            Month = month,
            StartDate = startDate,
            EndDate = endDate
        }).ToList();

        // Build response with totals
        return new MonthlyReportResponseModel
        {
            Year = year,
            Month = month,
            Items = items,
            TotalBudget = items.Sum(x => x.BudgetAmount),
            TotalSpent = items.Sum(x => x.SpentAmount),
            TotalRemaining = items.Sum(x => x.RemainingAmount),
            OverBudgetCount = items.Count(x => x.IsOverBudget)
        };
    }
}

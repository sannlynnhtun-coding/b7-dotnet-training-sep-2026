using Dapper;
using Microsoft.Data.SqlClient;
using Sep2026.AyeChan.ExpenseTracker.WebApi.Models;

namespace Sep2026.AyeChan.ExpenseTracker.WebApi.Services;

public class CategoryService : ICategoryService
{
    private readonly string connectionString;

    public CategoryService(IConfiguration configuration)
    {
        // IConfiguration is injected by DI; read connection string from appsettings.json
        connectionString = configuration.GetConnectionString("DbConnection")!;
    }

    public List<CategoryModel> Read()
    {
        using var connection = new SqlConnection(connectionString);

        // Select active categories only
        string query = @"SELECT [CategoryId], [CategoryName], [DeleteFlag]
                         FROM [dbo].[Tbl_Category]
                         WHERE [DeleteFlag] = 0
                         ORDER BY [CategoryId]";

        return connection.Query<CategoryModel>(query).ToList();
    }

    public CategoryModel? Edit(int id)
    {
        using var connection = new SqlConnection(connectionString);

        // Get one active category by id
        string query = @"SELECT [CategoryId], [CategoryName], [DeleteFlag]
                         FROM [dbo].[Tbl_Category]
                         WHERE [CategoryId] = @CategoryId AND [DeleteFlag] = 0";

        return connection.QueryFirstOrDefault<CategoryModel>(query, new { CategoryId = id });
    }

    public bool IsDuplicateName(string categoryName, int excludeId = 0)
    {
        using var connection = new SqlConnection(connectionString);

        // Duplicate check among active categories (excludeId = 0 means check all)
        string query = @"SELECT COUNT(*)
                         FROM [dbo].[Tbl_Category]
                         WHERE [CategoryName] = @CategoryName
                           AND [DeleteFlag] = 0
                           AND [CategoryId] <> @CategoryId";

        int count = connection.ExecuteScalar<int>(query, new { CategoryName = categoryName, CategoryId = excludeId });
        return count > 0;
    }

    public int CountActiveExpenses(int id)
    {
        using var connection = new SqlConnection(connectionString);

        // Count active expenses that still use this category
        string query = @"SELECT COUNT(*)
                         FROM [dbo].[Tbl_Expense]
                         WHERE [CategoryId] = @CategoryId AND [DeleteFlag] = 0";

        return connection.ExecuteScalar<int>(query, new { CategoryId = id });
    }

    public int Create(string categoryName)
    {
        using var connection = new SqlConnection(connectionString);

        // Insert new category
        string query = @"INSERT INTO [dbo].[Tbl_Category] ([CategoryName], [DeleteFlag])
                         VALUES (@CategoryName, 0)";

        return connection.Execute(query, new { CategoryName = categoryName });
    }

    public int Update(int id, string categoryName)
    {
        using var connection = new SqlConnection(connectionString);

        // Update only if the category is still active
        string query = @"UPDATE [dbo].[Tbl_Category]
                         SET [CategoryName] = @CategoryName
                         WHERE [CategoryId] = @CategoryId AND [DeleteFlag] = 0";

        return connection.Execute(query, new { CategoryId = id, CategoryName = categoryName });
    }

    public int Delete(int id)
    {
        using var connection = new SqlConnection(connectionString);

        // Soft delete
        string query = @"UPDATE [dbo].[Tbl_Category]
                         SET [DeleteFlag] = 1
                         WHERE [CategoryId] = @CategoryId AND [DeleteFlag] = 0";

        return connection.Execute(query, new { CategoryId = id });
    }
}
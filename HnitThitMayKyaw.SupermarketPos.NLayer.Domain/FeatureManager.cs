namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Categories

        services.AddScoped<ICategoryService, CategoryService>();

        #endregion

        #region Customers

        services.AddScoped<ICustomerService, CustomerService>();

        #endregion

        #region Employees

        services.AddScoped<IEmployeeService, EmployeeService>();

        #endregion

        return services;
    }
}

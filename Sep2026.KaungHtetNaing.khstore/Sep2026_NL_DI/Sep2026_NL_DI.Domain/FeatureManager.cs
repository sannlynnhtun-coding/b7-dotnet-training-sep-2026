namespace Sep2026_NL_DI.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Store

        services.AddScoped<IStoreService, StoreService>();

        #endregion

        return services;
    }
}

namespace Book.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Authors

        services.AddScoped<IAuthorService, AuthorService>();

        #endregion

        #region Books

        services.AddScoped<IBookService, BookService>();

        #endregion

        return services;
    }
}

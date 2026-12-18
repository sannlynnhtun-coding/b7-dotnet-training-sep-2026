using Microsoft.Extensions.DependencyInjection;
using Sep2026.GameShop.Domain.Features.BookingFeature;
using Sep2026.GameShop.Domain.Features.CustomerFeature;
using Sep2026.GameShop.Domain.Features.GameConsoleCategoryFeature;
using Sep2026.GameShop.Domain.Features.GameConsoleFeature;
using Sep2026.GameShop.Domain.Features.GameFeature;
using Sep2026.GameShop.Domain.Features.GameSessionFeature;
using Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

namespace Sep2026.GameShop.Domain.Features;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Booking and game sessions

        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IGameSessionService, GameSessionService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IPointSystemService, PointSystemService>();

        #endregion

        #region Games and consoles

        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IGameConsoleService, GameConsoleService>();
        services.AddScoped<IGameConsoleCategoryService, GameConsoleCategoryService>();

        #endregion

        return services;
    }
}

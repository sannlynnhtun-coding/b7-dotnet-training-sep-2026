using Microsoft.Extensions.DependencyInjection;
using Sep2026.GameShopWebApi.Domain.Features.BookingFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameConsoleCategoryFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameConsoleFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameSessionFeature;

namespace Sep2026.GameShopWebApi.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Booking and game sessions

        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IGameSessionService, GameSessionService>();

        #endregion

        #region Games and consoles

        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IGameConsoleService, GameConsoleService>();
        services.AddScoped<IGameConsoleCategoryService, GameConsoleCategoryService>();

        #endregion

        return services;
    }
}

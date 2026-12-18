using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Sep2026.GameShop.Domain.Shared.PointSystemClient;

public static class PointSystemManager
{
    public static IServiceCollection AddPointSystemHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("LoyaltyPointSystemClient", client =>
        {
            client.BaseAddress = new Uri(configuration["LoyaltyPointSystem:BaseUrl"]!);
            client.DefaultRequestHeaders.Add("x-api-key", configuration["LoyaltyPointSystem:ApiKey"]);
            client.DefaultRequestHeaders.Add("x-system-id", configuration["LoyaltyPointSystem:SystemId"]);
        });

        services.AddScoped<IPointSystemClient, PointSystemClient>();
        return services;
    }
}

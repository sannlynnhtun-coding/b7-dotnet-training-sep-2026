using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;
using Sep2026.SwanHtetSoe.WalletShop.Domain.Features.SaleFeature.SaleReport;
using Sep2026.WalletShop.Domain.Features.DailyClaimFeature;
using Sep2026.WalletShop.Domain.Features.PointFeature;
using Sep2026.WalletShop.Domain.Models.PointApi;
using Sep2026.WalletShop.Features.SaleFeature;
using Sep2026.WalletShop.Features.UserFeature;
using Sep2026.WalletShop.Features.WalletFeature;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WalletShopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<PointApiSettings>(builder.Configuration.GetSection(PointApiConstants.ConfigSection));

builder.Services.AddTransient<PointApiEnabledHandler>();
builder.Services.AddHttpClient(PointApiConstants.ClientName, (sp, client) =>
{
    var settings = sp.GetRequiredService<IOptionsMonitor<PointApiSettings>>().CurrentValue;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.DefaultRequestHeaders.Add("x-system-id", settings.SystemId);
    client.DefaultRequestHeaders.Add("x-api-key", settings.ApiKey);
    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
})
.AddHttpMessageHandler<PointApiEnabledHandler>();

builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISaleReportService, SaleReportService>();
builder.Services.AddScoped<IDailyClaimService, DailyClaimService>();
builder.Services.AddScoped<IPointApiClient, PointApiClient>();

builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<ISaleService>(sp =>
    new SalePointDecorator(
        sp.GetRequiredService<SaleService>(),
        sp.GetRequiredService<IPointApiClient>(),
        sp.GetRequiredService<IUserService>()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Features;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
});

#region Configure the loyalty point system as third party api

builder.Services.AddPointSystemHttpClient(builder.Configuration);

#endregion


#region Configure the game shop database

var connectionString = builder.Configuration.GetConnectionString("GameShopDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Server=.;Database=GameShopDb;Integrated Security=True;TrustServerCertificate=True;";
}

builder.Services.AddDbContext<GameShopAppDbContext>(options => options.UseSqlServer(connectionString));

#endregion

builder.Services.AddFeatures();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

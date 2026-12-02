using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Features.BookingFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameConsoleCategoryFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameConsoleFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameSessionFeature;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
});

//Db context
builder.Services.AddDbContext<GameShopAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//Service 
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IGameConsoleService, GameConsoleService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IGameSessionService, GameSessionService>();
builder.Services.AddScoped<IGameConsoleCategoryService, GameConsoleCategoryService>();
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

using Microsoft.EntityFrameworkCore;
using Sep2026_NL_DI.DataAccess.AppDbContextModels;
using Sep2026_NL_DI.Domain.Features.StoreFeature;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Between Builder and Build, add the injection
builder.Services.AddScoped<IStoreService, FakeStoreService>();
//builder.Services.AddScoped<IStoreService, StoreService>();


// Builder.Configuration can be use the value from appsettings.json
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

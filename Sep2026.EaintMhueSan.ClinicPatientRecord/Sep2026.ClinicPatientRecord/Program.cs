using Sep2026.ClinicPatientRecord.API.Data;
using Sep2026.ClinicPatientRecord.API.Repositories;
using Sep2026.ClinicPatientRecord.API.Service;
using Sep2026.ClinicPatientRecord.API.Interfaces.Repositories;
using Sep2026.ClinicPatientRecord.API.Interfaces.Services;
using Sep2026.ClinicPatientRecord.API.Interfaces;
var builder = WebApplication.CreateBuilder(args);

// Database Connection
builder.Services.AddSingleton<IDatabaseConnection, DatabaseConnection>();

// ===============================
// Data Access Layer - Repositories
// ===============================

builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();

// ===============================
// Business Logic Layer - Services
// ===============================

builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// ===============================
// Presentation Layer - Controllers
// ===============================

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
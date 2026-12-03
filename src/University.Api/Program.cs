using Microsoft.EntityFrameworkCore;
using University.Api.Data;
using University.Api.Endpoints;
using University.Domain.Application;
using University.Domain.Notifications;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// EF Core + SQLite; DbContext реєструється як Scoped (один на HTTP-запит)
builder.Services.AddDbContext<UniversityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Сервіси з ЛР №10
builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddScoped<IEnrollmentApplicationService, EnrollmentApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi(); // GET /openapi/v1.json

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapEnrollmentEndpoints();
app.MapConsultationEndpoints(); // міні-проєкт ЛР №13–15

app.Run();

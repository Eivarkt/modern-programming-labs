using University.Api.Endpoints;
using University.Api.Storage;
using University.Domain.Application;
using University.Domain.Notifications;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Сервіси з ЛР №10 підключаються через DI
builder.Services.AddSingleton<UniversityStore>();
builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddScoped<IEnrollmentApplicationService, EnrollmentApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi(); // GET /openapi/v1.json

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapEnrollmentEndpoints();

app.Run();

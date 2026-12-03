using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using University.App.Demos;
using University.Domain;
using University.Domain.Application;
using University.Domain.Notifications;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Терещенко О.Є.");
Console.WriteLine("Group: 301-пТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine(".NET: 10");

// ---------- Composition root: реєстрація залежностей ----------
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false);

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
});

builder.Services.AddSingleton<IStudentNotifier, ConsoleStudentNotifier>();
builder.Services.AddTransient<IEnrollmentApplicationService, EnrollmentApplicationService>();

using IHost host = builder.Build();
IConfiguration config = host.Services.GetRequiredService<IConfiguration>();

// ---------- Демонстрації лабораторних робіт ----------
OopDemo.Run();
ModernCSharpDemo.Run();
LinqDemo.Run();
DelegatesDemo.Run();
ValidationDemo.Run();
await JsonDemo.RunAsync(config);
await HttpDemo.RunAsync(config);
DiDemo.Run(host.Services);

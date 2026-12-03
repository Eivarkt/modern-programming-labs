using System.Text;
using Microsoft.Extensions.Configuration;
using University.App.Demos;
using University.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Терещенко О.Є.");
Console.WriteLine("Group: 301-пТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine(".NET: 10");

// Конфігурація з appsettings.json (копіюється у вихідний каталог збірки)
var configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
IConfiguration config = new ConfigurationBuilder()
    .AddJsonFile(configFile, optional: false)
    .Build();

OopDemo.Run();
ModernCSharpDemo.Run();
LinqDemo.Run();
DelegatesDemo.Run();
ValidationDemo.Run();
await JsonDemo.RunAsync(config);
await HttpDemo.RunAsync(config);

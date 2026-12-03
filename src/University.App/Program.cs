using System.Text;
using University.App.Demos;
using University.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Терещенко О.Є.");
Console.WriteLine("Group: 301-пТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine(".NET: 10");

OopDemo.Run();
ModernCSharpDemo.Run();
LinqDemo.Run();
DelegatesDemo.Run();
ValidationDemo.Run();

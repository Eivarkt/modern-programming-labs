using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using University.Domain;
using University.Domain.Application;
using University.Domain.Notifications;

namespace University.App.Demos;

/// <summary>ЛР №10: SOLID, Dependency Injection, ILogger.</summary>
public static class DiDemo
{
    public static void Run(IServiceProvider services)
    {
        Console.WriteLine("\n=== Lab 10: SOLID, DI, Logging ===");

        // Сервіс отримуємо з контейнера — граф залежностей будує DI
        var service = services.GetRequiredService<IEnrollmentApplicationService>();

        var course = new Course { Code = new CourseCode("CS", 205), Title = "Modern Programming Languages" };
        var anna = course.EnrollStudent(new Student { Name = "Anna Shevchenko", Email = "anna@uni.edu" });

        Console.WriteLine("\nScenario 1: valid grade");
        var result = service.AssignGrade(anna, 91);
        Console.WriteLine($"Result: {result}, grade: {anna.FinalGrade}");

        Console.WriteLine("\nScenario 2: grade out of range");
        result = service.AssignGrade(anna, 120);
        Console.WriteLine($"Result: {result}, grade is still: {anna.FinalGrade}");

        Console.WriteLine("\nScenario 3: completed enrollment");
        anna.Complete();
        result = service.AssignGrade(anna, 70);
        Console.WriteLine($"Result: {result}, grade is still: {anna.FinalGrade}, status: {anna.Status}");

        // OCP/DIP: замінюємо реалізацію IStudentNotifier, не змінюючи EnrollmentApplicationService
        Console.WriteLine("\nScenario 4: the same service with InMemoryStudentNotifier");
        var inMemoryNotifier = new InMemoryStudentNotifier();
        using var otherServices = new ServiceCollection()
            .AddLogging(b => b.AddSimpleConsole(o => o.SingleLine = true))
            .AddSingleton<IStudentNotifier>(inMemoryNotifier)
            .AddTransient<IEnrollmentApplicationService, EnrollmentApplicationService>()
            .BuildServiceProvider();

        var petro = course.EnrollStudent(new Student { Name = "Petro Bondar", Email = "petro@uni.edu" });
        otherServices.GetRequiredService<IEnrollmentApplicationService>().AssignGrade(petro, 78);

        foreach (var message in inMemoryNotifier.Messages)
            Console.WriteLine($"  Stored message -> {message.Email}: {message.Message}");
    }
}

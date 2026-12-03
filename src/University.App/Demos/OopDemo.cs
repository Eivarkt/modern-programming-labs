using University.Domain;
using University.Domain.Grading;

namespace University.App.Demos;

/// <summary>ЛР №2: демонстрація ООП-моделі предметної області.</summary>
public static class OopDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Lab 02: OOP domain model ===");

        var programming = new Course { Code = new CourseCode("CS", 101), Title = "Programming Basics" };
        var english = new Course
        {
            Code = new CourseCode("EN", 201),
            Title = "Technical English",
            GradingStrategy = new PassFailGradingStrategy()
        };

        programming.AddAssignment("Lab 1: Git", 10);
        programming.AddAssignment("Lab 2: OOP", 10);

        var anna = new Student { Name = "Anna Shevchenko", Email = "anna@uni.edu" };
        var petro = new Student { Name = "Petro Bondar", Email = "petro@uni.edu" };

        var annaProgramming = programming.EnrollStudent(anna);
        var petroProgramming = programming.EnrollStudent(petro);
        var annaEnglish = english.EnrollStudent(anna);

        annaProgramming.AssignGrade(92);
        petroProgramming.AssignGrade(55);
        annaEnglish.AssignGrade(74);
        annaProgramming.Complete();

        Console.WriteLine($"Course {programming}: {programming.Enrollments.Count} students, " +
                          $"{programming.Assignments.Count} assignments");
        foreach (var enrollment in programming.Enrollments.Concat(english.Enrollments))
            Console.WriteLine($"  {enrollment}");

        // Polymorphism: один і той самий виклик через змінну типу interface
        IGradingStrategy[] strategies = [new PercentageGradingStrategy(), new PassFailGradingStrategy()];
        foreach (IGradingStrategy strategy in strategies)
            Console.WriteLine($"  {strategy.Name,-10} -> 74 = {strategy.Evaluate(74)}, 45 = {strategy.Evaluate(45)}");

        // Модель не дозволяє порушити свій стан
        TryRun("Enroll Anna twice", () => programming.EnrollStudent(anna));
        TryRun("Grade 150", () => petroProgramming.AssignGrade(150));
        TryRun("Change grade of completed enrollment", () => annaProgramming.AssignGrade(60));
    }

    private static void TryRun(string title, Action action)
    {
        try
        {
            action();
            Console.WriteLine($"  [OK] {title}");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"  [Rejected] {title}: {ex.Message}");
        }
    }
}

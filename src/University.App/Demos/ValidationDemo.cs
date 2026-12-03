using System.Globalization;
using University.Domain;
using University.Domain.Exceptions;

namespace University.App.Demos;

/// <summary>ЛР №6: валідація даних та обробка винятків.</summary>
public static class ValidationDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Lab 06: Validation & Exceptions ===");

        var course = new Course { Code = new CourseCode("CS", 101), Title = "Programming Basics" };
        var anna = new Student { Name = "Anna Shevchenko", Email = "anna@uni.edu" };
        var enrollment = course.EnrollStudent(anna);

        int gradeAssignedCount = 0;
        enrollment.GradeAssigned += (_, _) => gradeAssignedCount++;

        // 1. Коректна операція
        Execute("AssignGrade(85)", () => enrollment.AssignGrade(85), enrollment, () => gradeAssignedCount);

        // 2. Некоректні операції
        Execute("AssignGrade(-1)", () => enrollment.AssignGrade(-1), enrollment, () => gradeAssignedCount);
        Execute("AssignGrade(101)", () => enrollment.AssignGrade(101), enrollment, () => gradeAssignedCount);
        Execute("EnrollStudent(Anna) again", () => course.EnrollStudent(anna), enrollment, () => gradeAssignedCount);
        Execute("new Student { Name = \"\" }",
            () => _ = new Student { Name = "", Email = "x@uni.edu" }, enrollment, () => gradeAssignedCount);
        Execute("Complete()", enrollment.Complete, enrollment, () => gradeAssignedCount);
        Execute("AssignGrade(60) after Complete()", () => enrollment.AssignGrade(60), enrollment, () => gradeAssignedCount);

        // 3. TryParse для числового введення
        Console.WriteLine("\nTryParse for user input:");
        var second = course.EnrollStudent(new Student { Name = "Petro Bondar", Email = "petro@uni.edu" });
        foreach (string input in new[] { "abc", "77,5", "" })
            ParseAndAssign(input, second);

        Console.Write("Enter a grade for Petro (0-100): ");
        string? userInput = Console.ReadLine();
        ParseAndAssign(userInput, second);
    }

    private static void Execute(string title, Action operation, Enrollment enrollment, Func<int> eventCount)
    {
        Console.WriteLine($"\nOperation: {title}");
        try
        {
            operation();
            Console.WriteLine("Result: success");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error (out of range): {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error (invalid argument): {ex.Message}");
        }
        catch (DomainRuleViolationException ex)
        {
            Console.WriteLine($"Error (domain rule '{ex.RuleName}'): {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error (invalid operation): {ex.Message}");
        }
        finally
        {
            Console.WriteLine($"Enrollment status: {enrollment.Status}, grade: {enrollment.FinalGrade?.ToString() ?? "none"}, " +
                              $"GradeAssigned raised: {eventCount()} time(s), students in course: {enrollment.Course.Enrollments.Count}");
        }
    }

    private static void ParseAndAssign(string? input, Enrollment enrollment)
    {
        string normalized = (input ?? "").Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double grade))
        {
            Console.WriteLine($"  Input '{input}': enter a valid number.");
            return;
        }

        try
        {
            enrollment.AssignGrade(grade);
            Console.WriteLine($"  Input '{input}': grade {grade} assigned.");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine($"  Input '{input}': grade must be in range 0..100.");
        }
    }
}

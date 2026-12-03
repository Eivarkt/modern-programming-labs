using University.App.Data;
using University.App.Services;
using University.App.Statistics;
using University.Domain;
using University.Domain.Extensions;

namespace University.App.Demos;

/// <summary>ЛР №5: Func, Action, Predicate, lambda, events, extension methods.</summary>
public static class DelegatesDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Lab 05: Delegates, Lambdas, Events, Extensions ===");

        // Action<string> — логер, який нічого не повертає
        Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

        // Func<double, double> — політики бонусів (lambda expressions)
        Func<double, double> noBonus = grade => grade;
        Func<double, double> plusFivePoints = grade => grade + 5;
        Func<double, double> plusTenPercent = grade => grade * 1.10;

        var course = new Course { Code = new CourseCode("CS", 205), Title = "Modern Programming Languages" };
        var notifications = new StudentNotificationService();
        var audit = new AuditService();

        var students = new[]
        {
            new Student { Name = "Anna Shevchenko", Email = "anna@uni.edu" },
            new Student { Name = "Petro Bondar", Email = "petro@uni.edu" },
            new Student { Name = "Olena Koval", Email = "olena@uni.edu" }
        };

        var policies = new[] { ("No bonus", noBonus), ("+5 points", plusFivePoints), ("+10%", plusTenPercent) };
        var rawGrades = new[] { 72.0, 88.0, 50.0 };

        for (int i = 0; i < students.Length; i++)
        {
            var enrollment = course.EnrollStudent(students[i]);                  // operation 1
            logger($"Enrolled {students[i].Name} to {course.Code}");

            // Підписка: один event — два subscribers
            enrollment.GradeAssigned += notifications.Handle;
            enrollment.GradeAssigned += audit.Handle;

            var (policyName, policy) = policies[i];
            enrollment.AssignGrade(rawGrades[i], policy);                        // operation 2
            logger($"Grade assigned to {students[i].Name} with policy '{policyName}'");

            enrollment.Complete();                                               // operation 3
            logger($"Enrollment completed: {enrollment.Status}");

            // Відписка після завершення роботи з об'єктом
            enrollment.GradeAssigned -= notifications.Handle;
            enrollment.GradeAssigned -= audit.Handle;
        }

        Console.WriteLine("\nExtension methods:");
        foreach (var e in course.Enrollments)
            Console.WriteLine($"  {e.GetSummary()} | excellent: {e.IsExcellent()}");

        // Predicate<T> — умова, що завжди повертає bool
        Predicate<StudentAverage> isAtRisk = s => s.AverageGrade < 60;

        var (_, allCourses) = SeedData.Create();
        var averages = new UniversityStatistics(allCourses.GetAll()).GetTopStudents(int.MaxValue);
        var atRisk = averages.FindAll(isAtRisk);
        Console.WriteLine($"\nStudents at risk (average < 60): {atRisk.Count}");
        foreach (var s in atRisk)
            Console.WriteLine($"  {s.Student.Name} — {s.AverageGrade:F1}");

        Console.WriteLine($"\nAudit records: {audit.Records.Count}");
    }
}

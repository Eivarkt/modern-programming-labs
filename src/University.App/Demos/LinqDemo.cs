using University.App.Data;
using University.App.Statistics;

namespace University.App.Demos;

/// <summary>ЛР №4: generic repository + LINQ.</summary>
public static class LinqDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Lab 04: Collections, Generics, LINQ ===");

        var (students, courses) = SeedData.Create();
        Console.WriteLine($"Test data: {students.Count} students, {courses.Count} courses");

        var stats = new UniversityStatistics(courses.GetAll());

        Console.WriteLine($"\n1. Active enrollments: {stats.GetActiveEnrollments().Count}");

        Console.WriteLine("\n2. Students with average grade > 80:");
        foreach (var s in stats.GetStudentsWithAverageAbove(80))
            Console.WriteLine($"   {s.Student.Name,-22} {s.AverageGrade:F1}");

        Console.WriteLine($"\n3. Overall average grade: {stats.GetOverallAverageGrade():F2}");

        Console.WriteLine("\n4. Top-5 students:");
        int place = 1;
        foreach (var s in stats.GetTopStudents())
            Console.WriteLine($"   {place++}. {s.Student.Name,-22} {s.AverageGrade:F1}");

        Console.WriteLine("\n5. Students per course:");
        foreach (var c in stats.GetStudentsCountPerCourse())
            Console.WriteLine($"   {c.Code,-7} {c.StudentsCount}");

        var assignments = stats.GetAllAssignments();
        Console.WriteLine($"\n6. All assignments (SelectMany): {assignments.Count}");
        foreach (var a in assignments.Take(4))
            Console.WriteLine($"   {a}");
        Console.WriteLine("   ...");

        Console.WriteLine("\n7. Most popular course(s):");
        foreach (var c in stats.GetMostPopularCourses())
            Console.WriteLine($"   {c} — {c.Enrollments.Count} students");

        Console.WriteLine("\n8. Students with at least one grade < 60:");
        Console.WriteLine("   " + string.Join(", ", stats.GetStudentsWithFailingGrade().Select(s => s.Name)));

        Console.WriteLine($"\n9. All completed enrollments have final grade: {stats.AllCompletedHaveFinalGrade()}");

        Console.WriteLine("\n10. Dictionary CourseCode -> AverageGrade:");
        foreach (var (code, avg) in stats.GetAverageGradeByCourse())
            Console.WriteLine($"   {code,-7} {avg}");
    }
}

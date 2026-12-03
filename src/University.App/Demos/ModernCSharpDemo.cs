using University.Domain;

namespace University.App.Demos;

/// <summary>ЛР №3: record, required, init, nullable та pattern matching.</summary>
public static class ModernCSharpDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== Lab 03: Modern C# data modeling ===");

        // record: value-based equality
        var code1 = new CourseCode("CS", 101);
        var code2 = new CourseCode("CS", 101);
        Console.WriteLine($"{code1} == {code2}: {code1 == code2}");          // True
        Console.WriteLine($"ReferenceEquals: {ReferenceEquals(code1, code2)}"); // False

        // with-expression створює копію record зі зміненим полем
        var code3 = code1 with { Number = 102 };
        Console.WriteLine($"Copy with Number=102: {code3}");

        // required + init + nullable
        var olena = new Student { Name = "Olena Koval", Email = "olena@uni.edu", MiddleName = "Ivanivna" };
        var ivan = new Student { Name = "Ivan Melnyk", Email = "ivan@uni.edu" }; // MiddleName = null
        // olena.Name = "Other";  // помилка компіляції: init-only property
        Console.WriteLine($"{olena.FullName}; middle name length: {olena.MiddleName?.Length ?? 0}");
        Console.WriteLine($"{ivan.FullName}; middle name length: {ivan.MiddleName?.Length ?? 0}");

        var course = new Course { Code = code1, Title = "Programming Basics" };
        var e1 = course.EnrollStudent(olena);
        var e2 = course.EnrollStudent(ivan);
        e1.AssignGrade(95);
        e1.Complete();
        e2.AssignGrade(52);
        e2.Complete();
        var e3 = course.EnrollStudent(new Student { Name = "Maria Lysenko", Email = "maria@uni.edu" });

        foreach (var e in new[] { e1, e2, e3 })
        {
            Console.WriteLine($"  {e.Student.Name,-15} | {e.Status,-9} | {e.GetEnrollmentStatusDescription(),-28} " +
                              $"| {e.GetGradeCategory(),-14} | {e.GetAchievement()}");
        }

        Console.WriteLine("Grade categories (relational patterns):");
        foreach (double g in new[] { 0, 59, 60, 73, 74, 89, 90, 100 })
            Console.WriteLine($"  {g,3} -> {GradeScale.GetCategory(g)}");
    }
}

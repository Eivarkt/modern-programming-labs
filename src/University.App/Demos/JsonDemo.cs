using System.Text.Json;
using Microsoft.Extensions.Configuration;
using University.App.Data;
using University.App.Reports;
using University.Domain;
using University.Domain.Extensions;

namespace University.App.Demos;

/// <summary>ЛР №7: JSON, файли та конфігурація.</summary>
public static class JsonDemo
{
    public static async Task RunAsync(IConfiguration config)
    {
        Console.WriteLine("\n=== Lab 07: JSON, files, configuration ===");

        string relativePath = config["Storage:FilePath"]
            ?? throw new InvalidOperationException("Storage:FilePath is not configured.");
        bool writeIndented = bool.TryParse(config["Storage:WriteIndented"], out bool indented) && indented;
        string filePath = Path.Combine(AppContext.BaseDirectory, relativePath);

        // 1. Формуємо звіт з актуальних даних предметної області
        var (_, courses) = SeedData.Create();
        List<EnrollmentReport> reports = courses.GetAll()
            .SelectMany(c => c.Enrollments)
            .Select(e => new EnrollmentReport(
                e.Student.Name,
                e.Course.Code.ToString(),
                e.Status.ToString(),
                e.FinalGrade,
                e.Status == EnrollmentStatus.Completed && e.IsPassed()))
            .ToList();

        var storage = new JsonReportStorage(writeIndented);

        // 2. Зберігаємо у файл
        await storage.SaveAsync(reports, filePath);
        Console.WriteLine($"Saved {reports.Count} records to: {filePath}");
        Console.WriteLine($"WriteIndented: {writeIndented}");

        // 3. Читаємо назад і виводимо
        var loaded = await LoadSafeAsync(storage, filePath);
        if (loaded is not null)
        {
            Console.WriteLine($"Loaded {loaded.Count} records. First 5:");
            foreach (var r in loaded.Take(5))
                Console.WriteLine($"  {r.StudentName,-22} {r.CourseCode,-7} {r.Status,-10} " +
                                  $"{r.FinalGrade?.ToString() ?? "—",5}  passed: {r.Passed}");

            int passedCount = loaded.Count(r => r.Passed);
            Console.WriteLine($"Successfully completed enrollments: {passedCount}");
        }

        // 4. Помилкові сценарії: відсутній файл та зіпсований JSON
        Console.WriteLine("\nError scenarios:");
        await LoadSafeAsync(storage, Path.Combine(AppContext.BaseDirectory, "data", "missing.json"));

        string brokenPath = Path.Combine(AppContext.BaseDirectory, "data", "broken.json");
        await File.WriteAllTextAsync(brokenPath, "[ { \"studentName\": \"Anna\", ");
        await LoadSafeAsync(storage, brokenPath);
    }

    private static async Task<List<EnrollmentReport>?> LoadSafeAsync(JsonReportStorage storage, string path)
    {
        try
        {
            return await storage.LoadAsync(path);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"  File not found: {Path.GetFileName(path)}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"  Invalid JSON in {Path.GetFileName(path)}: {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"  Cannot read {Path.GetFileName(path)}: {ex.Message}");
        }

        return null;
    }
}

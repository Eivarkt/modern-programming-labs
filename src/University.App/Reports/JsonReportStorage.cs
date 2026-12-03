using System.Text.Json;

namespace University.App.Reports;

/// <summary>Збереження та читання звіту у JSON-файлі (System.Text.Json).</summary>
public sealed class JsonReportStorage(bool writeIndented)
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = writeIndented,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SaveAsync(IReadOnlyCollection<EnrollmentReport> reports, string path)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(reports, _options);
        await File.WriteAllTextAsync(path, json);
    }

    /// <summary>
    /// Читає звіт. Може кинути FileNotFoundException або JsonException —
    /// їх обробляє код, який знає, як повідомити користувача.
    /// </summary>
    public async Task<List<EnrollmentReport>> LoadAsync(string path)
    {
        string json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<List<EnrollmentReport>>(json, _options)
               ?? throw new JsonException("The file does not contain a report list.");
    }
}

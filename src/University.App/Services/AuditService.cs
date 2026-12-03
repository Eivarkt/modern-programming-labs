using University.Domain.Events;

namespace University.App.Services;

/// <summary>Subscriber №2: веде журнал аудиту всіх виставлених оцінок.</summary>
public sealed class AuditService
{
    private readonly List<string> _records = [];

    public IReadOnlyList<string> Records => _records;

    public void Handle(object? sender, GradeAssignedEventArgs e)
    {
        string record = $"{DateTime.Now:HH:mm:ss} {e.Enrollment.Student.Name} {e.Enrollment.Course.Code}: " +
                        $"raw={e.RawGrade}, final={e.FinalGrade}";
        _records.Add(record);
        Console.WriteLine($"  [Audit] {record}");
    }
}

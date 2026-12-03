namespace University.Domain.Notifications;

public sealed record StudentNotification(string Email, string Message);

/// <summary>Реалізація №2: повідомлення зберігаються в колекції (зручно для тестів).</summary>
public sealed class InMemoryStudentNotifier : IStudentNotifier
{
    private readonly List<StudentNotification> _messages = [];

    public IReadOnlyList<StudentNotification> Messages => _messages;

    public void Notify(Student student, string message) =>
        _messages.Add(new StudentNotification(student.Email, message));
}

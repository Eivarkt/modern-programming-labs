namespace University.Domain.Notifications;

/// <summary>Реалізація №1: повідомлення виводяться в консоль.</summary>
public sealed class ConsoleStudentNotifier : IStudentNotifier
{
    public void Notify(Student student, string message) =>
        Console.WriteLine($"  [Console notifier] To {student.Email}: {message}");
}

using University.Domain.Events;

namespace University.App.Services;

/// <summary>Subscriber №1: «надсилає» студенту повідомлення про оцінку.</summary>
public sealed class StudentNotificationService
{
    public void Handle(object? sender, GradeAssignedEventArgs e)
    {
        Console.WriteLine($"  [Notification] To {e.Enrollment.Student.Email}: " +
                          $"your grade in {e.Enrollment.Course.Code} is {e.FinalGrade}");
    }
}

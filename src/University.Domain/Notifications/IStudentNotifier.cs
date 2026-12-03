namespace University.Domain.Notifications;

/// <summary>Абстракція зовнішньої залежності: як повідомити студента (DIP).</summary>
public interface IStudentNotifier
{
    void Notify(Student student, string message);
}

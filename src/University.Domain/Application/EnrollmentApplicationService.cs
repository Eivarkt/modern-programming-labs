using Microsoft.Extensions.Logging;
using University.Domain.Notifications;

namespace University.Domain.Application;

public enum GradeAssignmentResult
{
    Success,
    InvalidGrade,
    InvalidState
}

public interface IEnrollmentApplicationService
{
    GradeAssignmentResult AssignGrade(Enrollment enrollment, double grade, Func<double, double>? bonusPolicy = null);
}

/// <summary>
/// Прикладний сервіс: координує операцію «виставити оцінку».
/// SRP — сервіс лише координує (виклик домену + повідомлення + журнал),
/// а правила (діапазон 0–100, стан Active) залишаються в Enrollment.
/// DIP — залежить від абстракцій IStudentNotifier та ILogger, які надходять через конструктор.
/// </summary>
public sealed class EnrollmentApplicationService(
    IStudentNotifier notifier,
    ILogger<EnrollmentApplicationService> logger) : IEnrollmentApplicationService
{
    public GradeAssignmentResult AssignGrade(Enrollment enrollment, double grade, Func<double, double>? bonusPolicy = null)
    {
        ArgumentNullException.ThrowIfNull(enrollment);

        logger.LogInformation("Assigning grade {Grade} to {StudentName} in course {CourseCode}",
            grade, enrollment.Student.Name, enrollment.Course.Code.ToString());

        try
        {
            enrollment.AssignGrade(grade, bonusPolicy);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Grade {Grade} rejected for enrollment {EnrollmentId}: {Reason}",
                grade, enrollment.Id, ex.Message);
            return GradeAssignmentResult.InvalidGrade;
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning("Enrollment {EnrollmentId} cannot be graded in status {Status}: {Reason}",
                enrollment.Id, enrollment.Status, ex.Message);
            return GradeAssignmentResult.InvalidState;
        }

        notifier.Notify(enrollment.Student,
            $"Your grade in {enrollment.Course.Code} is {enrollment.FinalGrade} ({enrollment.GetGradeCategory()}).");

        logger.LogInformation("Grade {FinalGrade} assigned to {StudentName}, student notified",
            enrollment.FinalGrade, enrollment.Student.Name);

        return GradeAssignmentResult.Success;
    }
}

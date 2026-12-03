using University.Domain.Events;

namespace University.Domain;

/// <summary>
/// Зарахування студента на курс (entity).
/// Стан описується enum EnrollmentStatus, оцінка — nullable double.
/// Enrollment є publisher події GradeAssigned.
/// </summary>
public class Enrollment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Student Student { get; }
    public Course Course { get; }
    public EnrollmentStatus Status { get; private set; } = EnrollmentStatus.Active;

    /// <summary>null — оцінку ще не виставлено.</summary>
    public double? FinalGrade { get; private set; }

    /// <summary>Подія виникає після успішного виставлення оцінки.</summary>
    public event EventHandler<GradeAssignedEventArgs>? GradeAssigned;

    internal Enrollment(Student student, Course course)
    {
        Student = student;
        Course = course;
    }

    /// <summary>
    /// Виставляє оцінку. bonusPolicy (Func) дозволяє передати правило нарахування бонусу ззовні.
    /// </summary>
    public void AssignGrade(double grade, Func<double, double>? bonusPolicy = null)
    {
        // 1) перевірка аргументів
        if (double.IsNaN(grade))
            throw new ArgumentException("Grade must be a number.", nameof(grade));
        ArgumentOutOfRangeException.ThrowIfLessThan(grade, GradeScale.Min);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(grade, GradeScale.Max);

        // 2) перевірка стану об'єкта
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException(
                $"Grade cannot be changed: enrollment is {Status}.");

        // 3) лише після всіх перевірок змінюємо стан і викликаємо подію

        double finalGrade = Math.Clamp(bonusPolicy?.Invoke(grade) ?? grade, GradeScale.Min, GradeScale.Max);
        FinalGrade = Math.Round(finalGrade, 1);

        GradeAssigned?.Invoke(this, new GradeAssignedEventArgs(this, grade, FinalGrade.Value));
    }

    /// <summary>Встановлення збереженого стану під час відновлення з бази (лише для Course).</summary>
    internal void RestoreState(EnrollmentStatus status, double? finalGrade)
    {
        if (finalGrade is < GradeScale.Min or > GradeScale.Max)
            throw new ArgumentOutOfRangeException(nameof(finalGrade), "Grade must be in range 0..100.");

        Status = status;
        FinalGrade = finalGrade;
    }

    /// <summary>Завершує навчання: Completed, якщо оцінка прохідна, інакше Failed.</summary>
    public void Complete()
    {
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException($"Enrollment is already {Status}.");
        if (FinalGrade is null)
            throw new InvalidOperationException("Enrollment cannot be completed without a final grade.");

        Status = FinalGrade >= GradeScale.PassingGrade ? EnrollmentStatus.Completed : EnrollmentStatus.Failed;
    }

    public void Cancel()
    {
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException($"Enrollment is already {Status}.");

        Status = EnrollmentStatus.Cancelled;
    }

    // ---------- Pattern matching ----------

    public string GetEnrollmentStatusDescription() => Status switch
    {
        EnrollmentStatus.Active => "Студент навчається на курсі",
        EnrollmentStatus.Completed => "Курс успішно завершено",
        EnrollmentStatus.Failed => "Курс не складено",
        EnrollmentStatus.Cancelled => "Зарахування скасовано",
        _ => "Невідомий статус"
    };

    public string GetGradeCategory() =>
        FinalGrade is { } grade ? GradeScale.GetCategory(grade) : "No grade";

    /// <summary>Property pattern: стан + оцінка одночасно.</summary>
    public string GetAchievement() => this switch
    {
        { Status: EnrollmentStatus.Completed, FinalGrade: >= 90 } => "Honors",
        { Status: EnrollmentStatus.Completed } => "Passed",
        { Status: EnrollmentStatus.Failed } => "Retake required",
        { Status: EnrollmentStatus.Active, FinalGrade: null } => "Waiting for grade",
        _ => "-"
    };

    public string GetResult() =>
        FinalGrade is null ? "No grade" : Course.GradingStrategy.Evaluate(FinalGrade.Value);

    public override string ToString() =>
        $"{Student.Name} -> {Course.Code}: {GetResult()} [{Status}]";
}

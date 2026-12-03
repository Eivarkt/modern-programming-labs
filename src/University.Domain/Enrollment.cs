namespace University.Domain;

/// <summary>
/// Зарахування студента на курс (entity).
/// Стан описується enum EnrollmentStatus, оцінка — nullable double.
/// </summary>
public class Enrollment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Student Student { get; }
    public Course Course { get; }
    public EnrollmentStatus Status { get; private set; } = EnrollmentStatus.Active;

    /// <summary>null — оцінку ще не виставлено.</summary>
    public double? FinalGrade { get; private set; }

    internal Enrollment(Student student, Course course)
    {
        Student = student;
        Course = course;
    }

    public void AssignGrade(double grade)
    {
        if (grade < GradeScale.Min || grade > GradeScale.Max)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be in range 0..100.");
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException("Grade can be changed only for an active enrollment.");

        FinalGrade = grade;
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

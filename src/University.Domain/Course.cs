using University.Domain.Exceptions;
using University.Domain.Grading;

namespace University.Domain;

/// <summary>
/// Навчальний курс (entity). Course HAS Enrollments та Assignments (composition).
/// </summary>
public class Course
{
    private readonly List<Enrollment> _enrollments = [];
    private readonly List<Assignment> _assignments = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public required CourseCode Code { get; init; }
    public required string Title { get; init; }
    public IGradingStrategy GradingStrategy { get; init; } = new PercentageGradingStrategy();

    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();
    public IReadOnlyCollection<Assignment> Assignments => _assignments.AsReadOnly();

    public Enrollment EnrollStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        bool alreadyEnrolled = _enrollments.Any(e =>
            e.Student.Id == student.Id ||
            string.Equals(e.Student.Email, student.Email, StringComparison.OrdinalIgnoreCase));
        if (alreadyEnrolled)
            throw new DomainRuleViolationException("DuplicateEnrollment",
                $"{student.Name} is already enrolled in {Code}.");

        var enrollment = new Enrollment(student, this);
        _enrollments.Add(enrollment);
        return enrollment;
    }

    /// <summary>
    /// Відновлює раніше збережене зарахування (наприклад, прочитане з бази даних).
    /// Інкапсуляція не порушується: колекцію все одно змінює лише сам Course.
    /// </summary>
    public Enrollment RestoreEnrollment(Guid enrollmentId, Student student, EnrollmentStatus status, double? finalGrade)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (_enrollments.Any(e => e.Id == enrollmentId))
            throw new InvalidOperationException($"Enrollment {enrollmentId} is already loaded.");

        var enrollment = new Enrollment(student, this) { Id = enrollmentId };
        enrollment.RestoreState(status, finalGrade);
        _enrollments.Add(enrollment);
        return enrollment;
    }

    public void RemoveStudent(Guid studentId)
    {
        var enrollment = _enrollments.FirstOrDefault(e => e.Student.Id == studentId)
            ?? throw new InvalidOperationException("Student is not enrolled in this course.");
        if (enrollment.Status != EnrollmentStatus.Active)
            throw new InvalidOperationException("Only an active enrollment can be removed.");

        _enrollments.Remove(enrollment);
    }

    public Assignment AddAssignment(string title, int maxPoints)
    {
        var assignment = new Assignment(title, maxPoints);
        _assignments.Add(assignment);
        return assignment;
    }

    public override string ToString() => $"{Code} {Title}";
}

using University.Domain.Grading;

namespace University.Domain;

/// <summary>
/// Навчальний курс. Course HAS Enrollments та Assignments (composition).
/// Внутрішні колекції закриті — змінити їх можна лише через методи курсу.
/// </summary>
public class Course
{
    private readonly List<Enrollment> _enrollments = [];
    private readonly List<Assignment> _assignments = [];

    public Guid Id { get; } = Guid.NewGuid();
    public string Code { get; }
    public string Title { get; }
    public IGradingStrategy GradingStrategy { get; }

    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();
    public IReadOnlyCollection<Assignment> Assignments => _assignments.AsReadOnly();

    public Course(string code, string title, IGradingStrategy gradingStrategy)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Course code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Course title is required.", nameof(title));

        Code = code;
        Title = title;
        GradingStrategy = gradingStrategy ?? throw new ArgumentNullException(nameof(gradingStrategy));
    }

    public Enrollment EnrollStudent(Student student)
    {
        if (student is null)
            throw new ArgumentNullException(nameof(student));
        if (_enrollments.Any(e => e.Student.Id == student.Id))
            throw new InvalidOperationException($"{student.Name} is already enrolled in {Code}.");

        var enrollment = new Enrollment(student, this);
        _enrollments.Add(enrollment);
        return enrollment;
    }

    public void RemoveStudent(Guid studentId)
    {
        var enrollment = _enrollments.FirstOrDefault(e => e.Student.Id == studentId)
            ?? throw new InvalidOperationException("Student is not enrolled in this course.");
        if (enrollment.IsCompleted)
            throw new InvalidOperationException("A completed enrollment cannot be removed.");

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

namespace University.Domain;

/// <summary>
/// Зарахування студента на курс. Зберігає оцінку та стан (завершено чи ні).
/// Створюється лише через Course.EnrollStudent(), тому конструктор internal.
/// </summary>
public class Enrollment
{
    public Guid Id { get; } = Guid.NewGuid();
    public Student Student { get; }
    public Course Course { get; }
    public double? Grade { get; private set; }
    public bool IsCompleted { get; private set; }

    internal Enrollment(Student student, Course course)
    {
        Student = student;
        Course = course;
    }

    public void AssignGrade(double grade)
    {
        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be in range 0..100.");
        if (IsCompleted)
            throw new InvalidOperationException("Grade of a completed enrollment cannot be changed.");

        Grade = grade;
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new InvalidOperationException("Enrollment is already completed.");
        if (Grade is null)
            throw new InvalidOperationException("Enrollment cannot be completed without a grade.");

        IsCompleted = true;
    }

    /// <summary>Результат залежить від стратегії оцінювання курсу (polymorphism).</summary>
    public string GetResult() =>
        Grade is null ? "No grade" : Course.GradingStrategy.Evaluate(Grade.Value);

    public override string ToString() =>
        $"{Student.Name} -> {Course.Code}: {GetResult()}{(IsCompleted ? " [completed]" : "")}";
}

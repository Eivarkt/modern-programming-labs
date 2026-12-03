namespace University.Domain.Events;

/// <summary>Дані події «оцінку виставлено».</summary>
public sealed class GradeAssignedEventArgs(Enrollment enrollment, double rawGrade, double finalGrade) : EventArgs
{
    public Enrollment Enrollment { get; } = enrollment;
    public double RawGrade { get; } = rawGrade;
    public double FinalGrade { get; } = finalGrade;
}

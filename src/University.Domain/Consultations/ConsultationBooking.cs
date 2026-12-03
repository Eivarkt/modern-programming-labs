namespace University.Domain.Consultations;

/// <summary>Запис студента на консультацію (дочірня сутність Consultation).</summary>
public sealed class ConsultationBooking
{
    public Guid Id { get; }
    public Guid ConsultationId { get; }
    public string StudentName { get; }
    public string StudentEmail { get; }
    public DateTime BookedAt { get; }

    public ConsultationBooking(Guid id, Guid consultationId, string studentName, string studentEmail, DateTime bookedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentName);
        ArgumentException.ThrowIfNullOrWhiteSpace(studentEmail);
        if (!studentEmail.Contains('@'))
            throw new ArgumentException("Email must contain '@'.", nameof(studentEmail));

        Id = id;
        ConsultationId = consultationId;
        StudentName = studentName.Trim();
        StudentEmail = studentEmail.Trim();
        BookedAt = bookedAt;
    }
}

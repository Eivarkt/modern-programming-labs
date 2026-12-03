using University.Domain.Exceptions;

namespace University.Domain.Consultations;

public enum ConsultationStatus
{
    Open,
    Closed
}

/// <summary>
/// Консультація викладача. Consultation 1 -> N ConsultationBooking.
/// Бізнес-правила: студент не може записатися двічі; кількість записів не перевищує місткість;
/// на закриту консультацію записатися не можна.
/// </summary>
public sealed class Consultation
{
    public const int MaxCapacity = 100;

    private readonly List<ConsultationBooking> _bookings = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Topic { get; }
    public string TeacherName { get; }
    public DateTime StartsAt { get; }
    public int Capacity { get; }
    public Guid? CourseId { get; }
    public ConsultationStatus Status { get; private set; } = ConsultationStatus.Open;

    public IReadOnlyCollection<ConsultationBooking> Bookings => _bookings.AsReadOnly();
    public int FreePlaces => Capacity - _bookings.Count;

    public Consultation(string topic, string teacherName, DateTime startsAt, int capacity, Guid? courseId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
        ArgumentException.ThrowIfNullOrWhiteSpace(teacherName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(capacity, MaxCapacity);

        Topic = topic.Trim();
        TeacherName = teacherName.Trim();
        StartsAt = startsAt;
        Capacity = capacity;
        CourseId = courseId;
    }

    public ConsultationBooking Book(string studentName, string studentEmail)
    {
        // Перевірка аргументів — у конструкторі ConsultationBooking
        var booking = new ConsultationBooking(Guid.NewGuid(), Id, studentName, studentEmail, DateTime.UtcNow);

        if (Status == ConsultationStatus.Closed)
            throw new DomainRuleViolationException("ConsultationClosed", "Booking is closed for this consultation.");
        if (_bookings.Any(b => b.StudentEmail.Equals(booking.StudentEmail, StringComparison.OrdinalIgnoreCase)))
            throw new DomainRuleViolationException("DuplicateBooking", $"{booking.StudentEmail} is already booked.");
        if (_bookings.Count >= Capacity)
            throw new DomainRuleViolationException("CapacityExceeded", $"No free places (capacity {Capacity}).");

        _bookings.Add(booking);
        return booking;
    }

    public void Close()
    {
        if (Status == ConsultationStatus.Closed)
            throw new DomainRuleViolationException("AlreadyClosed", "Consultation is already closed.");

        Status = ConsultationStatus.Closed;
    }

    /// <summary>Відновлення збереженого стану з бази даних.</summary>
    public static Consultation Restore(Guid id, string topic, string teacherName, DateTime startsAt, int capacity,
        Guid? courseId, ConsultationStatus status, IEnumerable<ConsultationBooking> bookings)
    {
        var consultation = new Consultation(topic, teacherName, startsAt, capacity, courseId) { Id = id };
        consultation._bookings.AddRange(bookings);
        consultation.Status = status;
        return consultation;
    }
}

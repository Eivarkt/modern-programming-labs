namespace University.Api.Data;

/// <summary>Класи збереження для модуля «Запис на консультації».</summary>
public sealed class ConsultationRow
{
    public Guid Id { get; set; }
    public string Topic { get; set; } = "";
    public string TeacherName { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } = "Open";

    /// <summary>Необов'язковий зв'язок із курсом з ЛР №12.</summary>
    public Guid? CourseRowId { get; set; }

    /// <summary>Одна консультація — багато записів (one-to-many).</summary>
    public List<ConsultationBookingRow> Bookings { get; set; } = [];
}

public sealed class ConsultationBookingRow
{
    public Guid Id { get; set; }
    public Guid ConsultationRowId { get; set; }
    public ConsultationRow? Consultation { get; set; }
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public DateTime BookedAt { get; set; }
}

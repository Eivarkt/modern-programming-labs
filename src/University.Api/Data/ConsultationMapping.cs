using University.Api.Contracts;
using University.Domain.Consultations;

namespace University.Api.Data;

public static class ConsultationMapping
{
    public static Consultation ToDomain(this ConsultationRow row) =>
        Consultation.Restore(
            row.Id, row.Topic, row.TeacherName, row.StartsAt, row.Capacity, row.CourseRowId,
            Enum.Parse<ConsultationStatus>(row.Status),
            row.Bookings.Select(b => new ConsultationBooking(b.Id, row.Id, b.StudentName, b.StudentEmail, b.BookedAt)));

    public static ConsultationRow ToRow(this Consultation c) => new()
    {
        Id = c.Id,
        Topic = c.Topic,
        TeacherName = c.TeacherName,
        StartsAt = c.StartsAt,
        Capacity = c.Capacity,
        Status = c.Status.ToString(),
        CourseRowId = c.CourseId
    };

    public static ConsultationBookingRow ToRow(this ConsultationBooking b) => new()
    {
        Id = b.Id,
        ConsultationRowId = b.ConsultationId,
        StudentName = b.StudentName,
        StudentEmail = b.StudentEmail,
        BookedAt = b.BookedAt
    };

    public static ConsultationResponse ToResponse(this ConsultationRow row) => new(
        row.Id,
        row.Topic,
        row.TeacherName,
        row.StartsAt,
        row.Capacity,
        row.Capacity - row.Bookings.Count,
        row.Status,
        row.CourseRowId,
        row.Bookings
           .OrderBy(b => b.BookedAt)
           .Select(b => new BookingResponse(b.Id, b.StudentName, b.StudentEmail, b.BookedAt))
           .ToList());
}

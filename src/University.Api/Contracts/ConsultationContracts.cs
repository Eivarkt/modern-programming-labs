namespace University.Api.Contracts;

public sealed record CreateConsultationRequest(
    string Topic,
    string TeacherName,
    DateTime StartsAt,
    int Capacity,
    Guid? CourseId = null);

public sealed record CreateBookingRequest(string StudentName, string StudentEmail);

public sealed record BookingResponse(Guid Id, string StudentName, string StudentEmail, DateTime BookedAt);

public sealed record ConsultationResponse(
    Guid Id,
    string Topic,
    string TeacherName,
    DateTime StartsAt,
    int Capacity,
    int FreePlaces,
    string Status,
    Guid? CourseId,
    IReadOnlyList<BookingResponse> Bookings);

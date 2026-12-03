namespace University.Api.Contracts;

// ---------- Request DTO: лише дані, потрібні для операції ----------

public sealed record CreateEnrollmentRequest(
    Guid CourseId,
    string StudentName,
    string StudentEmail,
    string? MiddleName = null);

public sealed record GradeRequest(double Grade);

// ---------- Response DTO: що бачить клієнт ----------

public sealed record EnrollmentResponse(
    Guid Id,
    Guid CourseId,
    string CourseCode,
    string CourseTitle,
    Guid StudentId,
    string StudentName,
    string StudentEmail,
    string Status,
    double? FinalGrade,
    string GradeCategory);

public sealed record CourseResponse(Guid Id, string Code, string Title, int StudentsCount);

public sealed record ErrorResponse(string Error);

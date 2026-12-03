namespace University.App.Reports;

/// <summary>
/// DTO для експорту результатів навчання. Не має бізнес-правил —
/// лише дані, потрібні у звіті. FinalGrade nullable: для незавершеного навчання оцінки може не бути.
/// </summary>
public sealed record EnrollmentReport(
    string StudentName,
    string CourseCode,
    string Status,
    double? FinalGrade,
    bool Passed);

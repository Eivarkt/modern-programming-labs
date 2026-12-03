namespace University.Domain.Extensions;

/// <summary>Класичні extension methods для Enrollment.</summary>
public static class EnrollmentExtensions
{
    public static bool IsPassed(this Enrollment enrollment) =>
        enrollment.FinalGrade is { } grade && enrollment.Course.GradingStrategy.IsPassed(grade);

    public static string GetSummary(this Enrollment enrollment) =>
        $"{enrollment.Student.Name} | {enrollment.Course.Code} | {enrollment.Status} | " +
        $"grade: {enrollment.FinalGrade?.ToString("0.#") ?? "—"} | passed: {(enrollment.IsPassed() ? "yes" : "no")}";
}

/// <summary>Додаткове завдання: extension block (синтаксис C# 14).</summary>
public static class EnrollmentExtensionBlock
{
    extension(Enrollment enrollment)
    {
        public bool IsExcellent() => enrollment.FinalGrade >= 90;
    }
}

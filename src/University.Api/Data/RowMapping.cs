using University.Api.Contracts;
using University.Domain;
using University.Domain.Grading;

namespace University.Api.Data;

/// <summary>Перетворення між класами збереження, domain-моделлю та DTO.</summary>
public static class RowMapping
{
    /// <summary>Відновлює domain Course разом із зарахуваннями, щоб виконати предметні правила.</summary>
    public static Course ToDomain(this CourseRow row)
    {
        var course = new Course
        {
            Id = row.Id,
            Code = new CourseCode(row.Department, row.Number),
            Title = row.Title,
            GradingStrategy = row.GradingType == "PassFail"
                ? new PassFailGradingStrategy()
                : new PercentageGradingStrategy()
        };

        foreach (var e in row.Enrollments)
        {
            var student = new Student { Id = e.StudentId, Name = e.StudentName, Email = e.StudentEmail };
            course.RestoreEnrollment(e.Id, student, Enum.Parse<EnrollmentStatus>(e.Status), e.FinalGrade);
        }

        return course;
    }

    public static EnrollmentRow ToRow(this Enrollment e) => new()
    {
        Id = e.Id,
        CourseRowId = e.Course.Id,
        StudentId = e.Student.Id,
        StudentName = e.Student.Name,
        StudentEmail = e.Student.Email,
        Status = e.Status.ToString(),
        FinalGrade = e.FinalGrade
    };

    /// <summary>Копіює змінений domain-стан назад у рядок бази.</summary>
    public static void CopyStateTo(this Enrollment e, EnrollmentRow row)
    {
        row.Status = e.Status.ToString();
        row.FinalGrade = e.FinalGrade;
    }

    public static EnrollmentResponse ToResponse(this EnrollmentRow e) => new(
        e.Id,
        e.CourseRowId,
        e.Course is null ? "" : $"{e.Course.Department}-{e.Course.Number}",
        e.Course?.Title ?? "",
        e.StudentId,
        e.StudentName,
        e.StudentEmail,
        e.Status,
        e.FinalGrade,
        e.FinalGrade is { } grade ? GradeScale.GetCategory(grade) : "No grade");

    public static CourseResponse ToResponse(this CourseRow c) =>
        new(c.Id, $"{c.Department}-{c.Number}", c.Title, c.Enrollments.Count);
}

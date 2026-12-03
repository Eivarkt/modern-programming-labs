using University.Domain;

namespace University.Api.Contracts;

public static class Mapping
{
    public static EnrollmentResponse ToResponse(this Enrollment e) => new(
        e.Id,
        e.Course.Id,
        e.Course.Code.ToString(),
        e.Course.Title,
        e.Student.Id,
        e.Student.FullName,
        e.Student.Email,
        e.Status.ToString(),
        e.FinalGrade,
        e.GetGradeCategory());

    public static CourseResponse ToResponse(this Course c) =>
        new(c.Id, c.Code.ToString(), c.Title, c.Enrollments.Count);
}

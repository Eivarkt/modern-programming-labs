using University.Domain;
using University.Domain.Grading;

namespace University.Api.Storage;

/// <summary>
/// Тимчасове сховище в оперативній пам'яті (до ЛР №12).
/// Реєструється як Singleton; доступ до спільних даних захищено lock,
/// бо ASP.NET Core обробляє запити паралельно.
/// </summary>
public sealed class UniversityStore
{
    private readonly List<Course> _courses =
    [
        new Course
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Code = new CourseCode("CS", 101),
            Title = "Programming Basics"
        },
        new Course
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Code = new CourseCode("CS", 205),
            Title = "Modern Programming Languages"
        },
        new Course
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Code = new CourseCode("EN", 201),
            Title = "Technical English",
            GradingStrategy = new PassFailGradingStrategy()
        }
    ];

    public object SyncRoot { get; } = new();

    public IReadOnlyList<Course> Courses
    {
        get { lock (SyncRoot) return _courses.ToList(); }
    }

    public Course? FindCourse(Guid id)
    {
        lock (SyncRoot) return _courses.FirstOrDefault(c => c.Id == id);
    }

    public IReadOnlyList<Enrollment> GetEnrollments()
    {
        lock (SyncRoot) return _courses.SelectMany(c => c.Enrollments).ToList();
    }

    public Enrollment? FindEnrollment(Guid id)
    {
        lock (SyncRoot) return _courses.SelectMany(c => c.Enrollments).FirstOrDefault(e => e.Id == id);
    }

    /// <summary>Один студент може навчатися на кількох курсах — шукаємо його за email.</summary>
    public Student? FindStudentByEmail(string email)
    {
        lock (SyncRoot)
        {
            return _courses.SelectMany(c => c.Enrollments)
                           .Select(e => e.Student)
                           .FirstOrDefault(s => s.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}

using University.Domain;

namespace University.App.Statistics;

public sealed record StudentAverage(Student Student, double AverageGrade);

public sealed record CourseStudentsCount(CourseCode Code, int StudentsCount);

/// <summary>ЛР №4: LINQ-запити до даних університету (варіант 3).</summary>
public sealed class UniversityStatistics(IReadOnlyCollection<Course> courses)
{
    /// <summary>Усі зарахування всіх курсів (SelectMany).</summary>
    private IEnumerable<Enrollment> AllEnrollments => courses.SelectMany(c => c.Enrollments);

    private IEnumerable<Enrollment> Graded => AllEnrollments.Where(e => e.FinalGrade.HasValue);

    // 1. Активні зарахування
    public List<Enrollment> GetActiveEnrollments() =>
        AllEnrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();

    // Допоміжний запит: середня оцінка кожного студента (GroupBy + Average)
    private IEnumerable<StudentAverage> StudentAverages =>
        Graded.GroupBy(e => e.Student)
              .Select(g => new StudentAverage(g.Key, g.Average(e => e.FinalGrade!.Value)));

    // 2. Студенти із середньою оцінкою > 80
    public List<StudentAverage> GetStudentsWithAverageAbove(double threshold = 80) =>
        StudentAverages.Where(x => x.AverageGrade > threshold)
                       .OrderByDescending(x => x.AverageGrade)
                       .ToList();

    // 3. Середня оцінка всіх студентів
    public double GetOverallAverageGrade() =>
        Graded.Any() ? Graded.Average(e => e.FinalGrade!.Value) : 0;

    // 4. Top-5 студентів за середнім балом
    public List<StudentAverage> GetTopStudents(int count = 5) =>
        StudentAverages.OrderByDescending(x => x.AverageGrade)
                       .ThenBy(x => x.Student.Name)
                       .Take(count)
                       .ToList();

    // 5. Кількість студентів на кожному курсі (GroupBy)
    public List<CourseStudentsCount> GetStudentsCountPerCourse() =>
        AllEnrollments.GroupBy(e => e.Course.Code)
                      .Select(g => new CourseStudentsCount(g.Key, g.Count()))
                      .OrderBy(x => x.Code.ToString())
                      .ToList();

    // 6. Усі assignments усіх курсів (SelectMany)
    public List<Assignment> GetAllAssignments() =>
        courses.SelectMany(c => c.Assignments).ToList();

    // 7. Курс(и) з найбільшою кількістю студентів
    public List<Course> GetMostPopularCourses()
    {
        int max = courses.Max(c => c.Enrollments.Count);
        return courses.Where(c => c.Enrollments.Count == max).ToList();
    }

    // 8. Студенти, які мають хоча б одну оцінку < 60
    public List<Student> GetStudentsWithFailingGrade() =>
        Graded.Where(e => e.FinalGrade < GradeScale.PassingGrade)
              .Select(e => e.Student)
              .Distinct()
              .OrderBy(s => s.Name)
              .ToList();

    // 9. Чи всі completed enrollments мають підсумкову оцінку (All)
    public bool AllCompletedHaveFinalGrade() =>
        AllEnrollments.Where(e => e.Status == EnrollmentStatus.Completed)
                      .All(e => e.FinalGrade.HasValue);

    // 10. Dictionary: CourseCode -> AverageGrade
    public Dictionary<CourseCode, double> GetAverageGradeByCourse() =>
        courses.Where(c => c.Enrollments.Any(e => e.FinalGrade.HasValue))
               .ToDictionary(
                   c => c.Code,
                   c => Math.Round(c.Enrollments.Where(e => e.FinalGrade.HasValue)
                                               .Average(e => e.FinalGrade!.Value), 1));
}

using University.Domain;
using University.Domain.Grading;
using University.Domain.Repositories;

namespace University.App.Data;

/// <summary>Тестові дані для LINQ-запитів: 20 студентів, 5 курсів, ~60 зарахувань.</summary>
public static class SeedData
{
    private static readonly string[] FirstNames =
    [
        "Anna", "Petro", "Olena", "Ivan", "Maria", "Taras", "Iryna", "Andrii", "Sofiia", "Dmytro",
        "Oksana", "Bohdan", "Yulia", "Maksym", "Kateryna", "Serhii", "Viktoriia", "Oleh", "Daryna", "Roman"
    ];

    private static readonly string[] LastNames =
    [
        "Shevchenko", "Bondar", "Koval", "Melnyk", "Lysenko", "Tkachenko", "Kravchenko", "Boiko", "Moroz", "Savchenko",
        "Rudenko", "Marchenko", "Polishchuk", "Hnatiuk", "Pavlenko", "Ostapenko", "Zinchenko", "Levchenko", "Kushnir", "Romaniuk"
    ];

    public static (InMemoryRepository<Student> Students, InMemoryRepository<Course> Courses) Create()
    {
        var random = new Random(2026); // фіксований seed — однакові дані при кожному запуску

        var students = new InMemoryRepository<Student>();
        for (int i = 0; i < FirstNames.Length; i++)
        {
            students.Add(new Student
            {
                Name = $"{FirstNames[i]} {LastNames[i]}",
                Email = $"{FirstNames[i].ToLower()}.{LastNames[i].ToLower()}@uni.edu"
            });
        }

        var courses = new InMemoryRepository<Course>();
        courses.AddRange(
        [
            new Course { Code = new CourseCode("CS", 101), Title = "Programming Basics" },
            new Course { Code = new CourseCode("CS", 205), Title = "Modern Programming Languages" },
            new Course { Code = new CourseCode("MA", 110), Title = "Discrete Mathematics" },
            new Course { Code = new CourseCode("DB", 220), Title = "Databases" },
            new Course { Code = new CourseCode("EN", 201), Title = "Technical English", GradingStrategy = new PassFailGradingStrategy() }
        ]);

        foreach (var course in courses.GetAll())
        {
            for (int a = 1; a <= 3; a++)
                course.AddAssignment($"{course.Code} Lab {a}", 10 * a);
        }

        var courseList = courses.GetAll().ToList();
        foreach (var student in students.GetAll())
        {
            // кожен студент записується на 2–4 випадкові курси
            int count = random.Next(2, 5);
            foreach (var course in courseList.OrderBy(_ => random.Next()).Take(count))
            {
                var enrollment = course.EnrollStudent(student);
                int scenario = random.Next(10);

                if (scenario == 0)
                {
                    enrollment.Cancel();
                    continue;
                }

                if (scenario <= 7)
                {
                    enrollment.AssignGrade(random.Next(35, 101));
                    if (scenario <= 4)
                        enrollment.Complete();
                }
                // scenario 8–9: активне зарахування без оцінки
            }
        }

        return (students, courses);
    }
}

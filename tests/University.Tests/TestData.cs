using University.Domain;

namespace University.Tests;

/// <summary>Кожен тест створює власні дані — тести не залежать один від одного.</summary>
internal static class TestData
{
    public static Course CreateCourse() =>
        new() { Code = new CourseCode("CS", 101), Title = "Programming Basics" };

    public static Student CreateStudent(string name = "Anna Shevchenko", string email = "anna@uni.edu") =>
        new() { Name = name, Email = email };
}

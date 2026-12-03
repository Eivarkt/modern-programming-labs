using University.Domain;
using University.Domain.Exceptions;

namespace University.Tests;

public class CourseTests
{
    [Fact]
    public void EnrollStudent_NewStudent_AddsActiveEnrollment()
    {
        // Arrange
        var course = TestData.CreateCourse();
        var student = TestData.CreateStudent();

        // Act
        var enrollment = course.EnrollStudent(student);

        // Assert
        Assert.Single(course.Enrollments);
        Assert.Equal(EnrollmentStatus.Active, enrollment.Status);
        Assert.Same(student, enrollment.Student);
        Assert.Null(enrollment.FinalGrade);
    }

    [Fact]
    public void EnrollStudent_SameStudentTwice_ThrowsAndKeepsStudentsCount()
    {
        // Arrange
        var course = TestData.CreateCourse();
        var student = TestData.CreateStudent();
        course.EnrollStudent(student);

        // Act
        var exception = Assert.Throws<DomainRuleViolationException>(() => course.EnrollStudent(student));

        // Assert
        Assert.Equal("DuplicateEnrollment", exception.RuleName);
        Assert.Single(course.Enrollments);
    }

    [Fact]
    public void EnrollStudent_Null_ThrowsArgumentNullException()
    {
        var course = TestData.CreateCourse();

        Assert.Throws<ArgumentNullException>(() => course.EnrollStudent(null!));
        Assert.Empty(course.Enrollments);
    }
}

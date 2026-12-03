using University.Domain;

namespace University.Tests;

public class EnrollmentTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(87.5)]
    [InlineData(100)]
    public void AssignGrade_ValidGrade_SetsFinalGrade(double grade)
    {
        // Arrange
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());

        // Act
        enrollment.AssignGrade(grade);

        // Assert
        Assert.Equal(grade, enrollment.FinalGrade!.Value);
        Assert.Equal(EnrollmentStatus.Active, enrollment.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void AssignGrade_OutOfRange_ThrowsAndKeepsPreviousGrade(double invalidGrade)
    {
        // Arrange
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());
        enrollment.AssignGrade(75);

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => enrollment.AssignGrade(invalidGrade));
        Assert.Equal(75.0, enrollment.FinalGrade!.Value);
    }

    [Fact]
    public void AssignGrade_AfterComplete_ThrowsInvalidOperationAndKeepsGrade()
    {
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());
        enrollment.AssignGrade(90);
        enrollment.Complete();

        Assert.Throws<InvalidOperationException>(() => enrollment.AssignGrade(50));
        Assert.Equal(90.0, enrollment.FinalGrade!.Value);
        Assert.Equal(EnrollmentStatus.Completed, enrollment.Status);
    }

    [Theory]
    [InlineData(95, EnrollmentStatus.Completed)]
    [InlineData(40, EnrollmentStatus.Failed)]
    public void Complete_WithGrade_SetsStatusByGrade(double grade, EnrollmentStatus expected)
    {
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());
        enrollment.AssignGrade(grade);

        enrollment.Complete();

        Assert.Equal(expected, enrollment.Status);
    }

    [Fact]
    public void GradeAssigned_RaisedOnlyAfterValidGrade()
    {
        // Arrange
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());
        int eventCount = 0;
        enrollment.GradeAssigned += (_, _) => eventCount++;

        // Act: недопустима оцінка — події немає
        Assert.Throws<ArgumentOutOfRangeException>(() => enrollment.AssignGrade(150));
        int afterInvalid = eventCount;

        // Act: допустима оцінка — подія один раз
        enrollment.AssignGrade(80);

        // Assert
        Assert.Equal(0, afterInvalid);
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void GradeAssigned_TwoSubscribers_BothAreCalled()
    {
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());
        var received = new List<string>();
        enrollment.GradeAssigned += (_, e) => received.Add($"notify:{e.FinalGrade}");
        enrollment.GradeAssigned += (_, e) => received.Add($"audit:{e.FinalGrade}");

        enrollment.AssignGrade(70, grade => grade + 5);

        Assert.Equal(new[] { "notify:75", "audit:75" }, received);
    }
}

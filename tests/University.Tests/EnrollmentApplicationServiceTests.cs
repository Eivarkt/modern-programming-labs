using Microsoft.Extensions.Logging.Abstractions;
using University.Domain.Application;
using University.Domain.Notifications;

namespace University.Tests;

/// <summary>Додаткове завдання ЛР №10: зовнішня залежність підмінена InMemory-реалізацією.</summary>
public class EnrollmentApplicationServiceTests
{
    private static (EnrollmentApplicationService Service, InMemoryStudentNotifier Notifier) CreateService()
    {
        var notifier = new InMemoryStudentNotifier();
        var service = new EnrollmentApplicationService(notifier, NullLogger<EnrollmentApplicationService>.Instance);
        return (service, notifier);
    }

    [Fact]
    public void AssignGrade_Valid_NotifiesStudentOnce()
    {
        var (service, notifier) = CreateService();
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());

        var result = service.AssignGrade(enrollment, 88);

        Assert.Equal(GradeAssignmentResult.Success, result);
        var message = Assert.Single(notifier.Messages);
        Assert.Equal("anna@uni.edu", message.Email);
    }

    [Fact]
    public void AssignGrade_OutOfRange_ReturnsInvalidGradeWithoutNotification()
    {
        var (service, notifier) = CreateService();
        var enrollment = TestData.CreateCourse().EnrollStudent(TestData.CreateStudent());

        var result = service.AssignGrade(enrollment, 150);

        Assert.Equal(GradeAssignmentResult.InvalidGrade, result);
        Assert.Null(enrollment.FinalGrade);
        Assert.Empty(notifier.Messages);
    }
}

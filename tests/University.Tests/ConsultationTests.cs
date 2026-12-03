using University.Domain.Consultations;
using University.Domain.Exceptions;

namespace University.Tests;

/// <summary>Міні-проєкт: тести правил запису на консультації.</summary>
public class ConsultationTests
{
    private static Consultation CreateConsultation(int capacity = 2) =>
        new("EF Core Q&A", "Dvirna O.A.", new DateTime(2026, 12, 15, 14, 0, 0), capacity);

    [Fact]
    public void Book_OpenConsultation_AddsBookingAndDecreasesFreePlaces()
    {
        // Arrange
        var consultation = CreateConsultation(capacity: 2);

        // Act
        var booking = consultation.Book("Anna Shevchenko", "anna@uni.edu");

        // Assert
        Assert.Single(consultation.Bookings);
        Assert.Equal(2, consultation.FreePlaces);
        Assert.Equal(consultation.Id, booking.ConsultationId);
    }

    [Fact]
    public void Book_SameStudentTwice_ThrowsAndKeepsBookingsCount()
    {
        var consultation = CreateConsultation();
        consultation.Book("Anna Shevchenko", "anna@uni.edu");

        var ex = Assert.Throws<DomainRuleViolationException>(
            () => consultation.Book("Anna S.", "ANNA@uni.edu"));

        Assert.Equal("DuplicateBooking", ex.RuleName);
        Assert.Single(consultation.Bookings);
    }

    [Fact]
    public void Book_WhenCapacityReached_ThrowsCapacityExceeded()
    {
        var consultation = CreateConsultation(capacity: 1);
        consultation.Book("Anna Shevchenko", "anna@uni.edu");

        var ex = Assert.Throws<DomainRuleViolationException>(
            () => consultation.Book("Petro Bondar", "petro@uni.edu"));

        Assert.Equal("CapacityExceeded", ex.RuleName);
        Assert.Equal(0, consultation.FreePlaces);
    }

    [Fact]
    public void Book_ClosedConsultation_Throws()
    {
        var consultation = CreateConsultation();
        consultation.Close();

        var ex = Assert.Throws<DomainRuleViolationException>(
            () => consultation.Book("Anna Shevchenko", "anna@uni.edu"));

        Assert.Equal("ConsultationClosed", ex.RuleName);
        Assert.Empty(consultation.Bookings);
    }

    [Fact]
    public void Close_Twice_ThrowsAndStaysClosed()
    {
        var consultation = CreateConsultation();
        consultation.Close();

        Assert.Throws<DomainRuleViolationException>(consultation.Close);
        Assert.Equal(ConsultationStatus.Closed, consultation.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public void Constructor_InvalidCapacity_ThrowsArgumentOutOfRange(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateConsultation(capacity));
    }

    [Theory]
    [InlineData("", "anna@uni.edu")]
    [InlineData("Anna", "no-at-sign")]
    public void Book_InvalidStudentData_ThrowsArgumentException(string name, string email)
    {
        var consultation = CreateConsultation();

        Assert.ThrowsAny<ArgumentException>(() => consultation.Book(name, email));
        Assert.Empty(consultation.Bookings);
    }
}

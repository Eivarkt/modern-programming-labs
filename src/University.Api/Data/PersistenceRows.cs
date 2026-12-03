namespace University.Api.Data;

/// <summary>
/// Класи збереження (persistence models). Прості класи з public set — лише для EF Core.
/// Domain entities залишаються інкапсульованими.
/// </summary>
public sealed class CourseRow
{
    public Guid Id { get; set; }
    public string Department { get; set; } = "";
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public string GradingType { get; set; } = "Percentage";

    /// <summary>Один курс — багато зарахувань (one-to-many).</summary>
    public List<EnrollmentRow> Enrollments { get; set; } = [];
}

public sealed class EnrollmentRow
{
    public Guid Id { get; set; }

    /// <summary>Foreign key на CourseRow.</summary>
    public Guid CourseRowId { get; set; }
    public CourseRow? Course { get; set; }

    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public string Status { get; set; } = "Active";
    public double? FinalGrade { get; set; }
}

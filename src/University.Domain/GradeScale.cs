namespace University.Domain;

/// <summary>Шкала оцінювання університету (relational patterns).</summary>
public static class GradeScale
{
    public const double Min = 0;
    public const double Max = 100;
    public const double PassingGrade = 60;

    public static string GetCategory(double grade) => grade switch
    {
        < Min or > Max => throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be in range 0..100."),
        < 60 => "Unsatisfactory",
        < 74 => "Satisfactory",
        < 90 => "Good",
        _ => "Excellent"
    };
}

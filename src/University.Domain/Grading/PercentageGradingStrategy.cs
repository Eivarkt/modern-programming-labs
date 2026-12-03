namespace University.Domain.Grading;

/// <summary>Оцінювання у відсотках (0–100), прохідний бал — 60.</summary>
public class PercentageGradingStrategy : IGradingStrategy
{
    public const double PassingGrade = 60;

    public string Name => "Percentage";

    public string Evaluate(double grade) => $"{grade:0.#}%";

    public bool IsPassed(double grade) => grade >= PassingGrade;
}

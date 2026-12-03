namespace University.Domain.Grading;

/// <summary>Оцінювання за системою «зараховано / не зараховано».</summary>
public class PassFailGradingStrategy : IGradingStrategy
{
    private readonly double _threshold;

    public PassFailGradingStrategy(double threshold = 60)
    {
        if (threshold is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold must be in range 0..100.");
        _threshold = threshold;
    }

    public string Name => "Pass/Fail";

    public string Evaluate(double grade) => IsPassed(grade) ? "Pass" : "Fail";

    public bool IsPassed(double grade) => grade >= _threshold;
}

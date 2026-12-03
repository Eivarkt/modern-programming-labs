namespace University.Domain.Grading;

/// <summary>Abstraction: спосіб інтерпретації оцінки студента.</summary>
public interface IGradingStrategy
{
    string Name { get; }

    /// <summary>Текстове представлення результату (наприклад, "87%" або "Pass").</summary>
    string Evaluate(double grade);

    bool IsPassed(double grade);
}

namespace University.Domain;

/// <summary>Навчальне завдання курсу (лабораторна, контрольна тощо).</summary>
public class Assignment
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public int MaxPoints { get; }

    public Assignment(string title, int maxPoints)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Assignment title is required.", nameof(title));
        if (maxPoints <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxPoints), "Max points must be greater than zero.");

        Title = title;
        MaxPoints = maxPoints;
    }

    public override string ToString() => $"{Title} (max {MaxPoints})";
}

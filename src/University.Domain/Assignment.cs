namespace University.Domain;

/// <summary>Навчальне завдання курсу (лабораторна, контрольна тощо).</summary>
public class Assignment
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public int MaxPoints { get; }

    public Assignment(string title, int maxPoints)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPoints);

        Title = title;
        MaxPoints = maxPoints;
    }

    public override string ToString() => $"{Title} (max {MaxPoints})";
}

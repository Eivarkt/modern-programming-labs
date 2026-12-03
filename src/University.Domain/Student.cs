namespace University.Domain;

/// <summary>Студент — entity, тому залишається class.</summary>
public class Student
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>required — компілятор змусить задати ім'я під час створення.</summary>
    public required string Name { get; init; }

    public required string Email { get; init; }

    /// <summary>По батькові може бути відсутнім — тому string?.</summary>
    public string? MiddleName { get; init; }

    public string FullName => MiddleName is null ? Name : $"{Name} {MiddleName}";

    public override string ToString() => $"{FullName} <{Email}>";
}

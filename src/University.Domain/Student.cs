namespace University.Domain;

/// <summary>Студент — entity, тому залишається class.</summary>
public class Student
{
    private readonly string _name = "";
    private readonly string _email = "";

    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>required — компілятор змусить задати ім'я; init-аксесор перевіряє значення.</summary>
    public required string Name
    {
        get => _name;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Name));
            _name = value.Trim();
        }
    }

    public required string Email
    {
        get => _email;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Email));
            if (!value.Contains('@'))
                throw new ArgumentException("Email must contain '@'.", nameof(Email));
            _email = value.Trim();
        }
    }

    /// <summary>По батькові може бути відсутнім — тому string?.</summary>
    public string? MiddleName { get; init; }

    public string FullName => MiddleName is null ? Name : $"{Name} {MiddleName}";

    public override string ToString() => $"{FullName} <{Email}>";
}

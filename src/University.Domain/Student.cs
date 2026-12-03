namespace University.Domain;

/// <summary>Студент — entity з власною identity (Id).</summary>
public class Student
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Email { get; }

    public Student(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Student name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email is required.", nameof(email));

        Name = name;
        Email = email;
    }

    public override string ToString() => $"{Name} <{Email}>";
}

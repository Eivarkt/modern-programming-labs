namespace University.Domain;

/// <summary>
/// Value object «код курсу», наприклад CS-101.
/// record дає value-based equality: два коди з однаковими значеннями рівні.
/// </summary>
public sealed record CourseCode(string Department, int Number)
{
    public override string ToString() => $"{Department}-{Number}";
}

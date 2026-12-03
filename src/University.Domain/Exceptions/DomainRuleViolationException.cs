namespace University.Domain.Exceptions;

/// <summary>
/// Порушення конкретного правила предметної області.
/// Успадковано від InvalidOperationException, тому старий код, що ловить InvalidOperationException,
/// продовжує працювати, а новий може окремо реагувати саме на порушення правила (за RuleName).
/// </summary>
public sealed class DomainRuleViolationException : InvalidOperationException
{
    public string RuleName { get; }

    public DomainRuleViolationException(string ruleName, string message) : base(message)
    {
        RuleName = ruleName;
    }
}

namespace SetupInstaller.Domain.ValueObjects;

public enum IniRuleCondition
{
    ShouldBe,
    ShouldNotBe
}

public class IniValidationRule
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Section { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public IniRuleCondition Condition { get; set; } = IniRuleCondition.ShouldBe;

    public bool Evaluate(string? actualValue)
    {
        if (Condition == IniRuleCondition.ShouldBe)
            return string.Equals(actualValue, Value, StringComparison.OrdinalIgnoreCase);
        else
            return !string.Equals(actualValue, Value, StringComparison.OrdinalIgnoreCase);
    }
}

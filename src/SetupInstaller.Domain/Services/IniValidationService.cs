using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.ValueObjects;

namespace SetupInstaller.Domain.Services;

public class IniValidationService
{
    public (bool IsValid, IEnumerable<string> FailedRules) Validate(
        IReadOnlyDictionary<string, Dictionary<string, string>> iniData,
        IEnumerable<IniValidationRule> rules)
    {
        var failed = new List<string>();
        foreach (var rule in rules)
        {
            string? actualValue = null;
            if (iniData.TryGetValue(rule.Section, out var section))
                section.TryGetValue(rule.Key, out actualValue);

            if (!rule.Evaluate(actualValue))
                failed.Add($"[{rule.Section}] {rule.Key}: expected {rule.Condition} '{rule.Value}', got '{actualValue}'");
        }

        return (!failed.Any(), failed);
    }
}

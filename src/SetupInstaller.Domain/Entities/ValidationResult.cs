namespace SetupInstaller.Domain.Entities;

/// <summary>리소스 개별 검사 규칙의 결과.</summary>
public record ValidationResult(string RuleName, bool IsValid, string? Message = null)
{
    public static ValidationResult Pass(string ruleName)
        => new(ruleName, true);

    public static ValidationResult Fail(string ruleName, string message)
        => new(ruleName, false, message);

    /// <summary>여러 결과를 하나로 병합한다. 하나라도 실패하면 전체 실패.</summary>
    public static ValidationResult Merge(IEnumerable<ValidationResult> results)
    {
        var list = results.ToList();
        bool allValid = list.All(r => r.IsValid);
        string? msg = allValid
            ? null
            : string.Join("; ", list.Where(r => !r.IsValid).Select(r => r.Message));
        return new ValidationResult("Merged", allValid, msg);
    }
}

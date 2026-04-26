namespace SetupInstaller.Domain.Entities;

/// <summary>모든 리소스에 대한 검증 결과를 모아놓은 보고서.</summary>
public class ValidationReport
{
    public IReadOnlyList<ValidationResult> A { get; init; } = Array.Empty<ValidationResult>();
    public IReadOnlyList<ValidationResult> B { get; init; } = Array.Empty<ValidationResult>();
    public IReadOnlyList<ValidationResult> C { get; init; } = Array.Empty<ValidationResult>();
    public IReadOnlyList<ValidationResult> D { get; init; } = Array.Empty<ValidationResult>();

    public bool IsAllValid =>
        A.All(r => r.IsValid) &&
        B.All(r => r.IsValid) &&
        C.All(r => r.IsValid) &&
        D.All(r => r.IsValid);
}

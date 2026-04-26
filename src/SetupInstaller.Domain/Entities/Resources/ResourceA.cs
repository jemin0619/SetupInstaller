using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Domain.Entities.Resources;

/// <summary>
/// 리소스 A 도메인 모델. CSV 형태로 추출된다.
/// 실제 비즈니스 로직에 따라 Rows 의 내용과 Validate 규칙을 구체화한다.
/// </summary>
public class ResourceA : IResource
{
    public IReadOnlyList<string> Rows { get; }

    public ResourceA(IReadOnlyList<string> rows)
    {
        Rows = rows;
    }

    public bool IsReady => Rows.Count > 0;

    public IReadOnlyList<ValidationResult> Validate()
    {
        return new[]
        {
            ValidateNotEmpty(),
            ValidateRowFormat()
        };
    }

    private ValidationResult ValidateNotEmpty()
        => Rows.Count > 0
            ? ValidationResult.Pass("NotEmpty")
            : ValidationResult.Fail("NotEmpty", "ResourceA has no rows.");

    private ValidationResult ValidateRowFormat()
        => Rows.All(r => !string.IsNullOrWhiteSpace(r))
            ? ValidationResult.Pass("RowFormat")
            : ValidationResult.Fail("RowFormat", "One or more rows are empty or whitespace.");
}

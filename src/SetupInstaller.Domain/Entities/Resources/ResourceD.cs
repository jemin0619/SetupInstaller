using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Domain.Entities.Resources;

/// <summary>
/// 리소스 D 도메인 모델. TXT 형태로 추출된다.
/// 생성을 위해 ResourceA 와 ResourceC 가 선행되어야 한다.
/// </summary>
public class ResourceD : IResource
{
    public IReadOnlyList<string> Lines { get; }

    public ResourceD(IReadOnlyList<string> lines)
    {
        Lines = lines;
    }

    public bool IsReady => Lines.Count > 0;

    public IReadOnlyList<ValidationResult> Validate()
    {
        return new[]
        {
            ValidateNotEmpty(),
            ValidateLineFormat()
        };
    }

    private ValidationResult ValidateNotEmpty()
        => Lines.Count > 0
            ? ValidationResult.Pass("NotEmpty")
            : ValidationResult.Fail("NotEmpty", "ResourceD has no lines.");

    private ValidationResult ValidateLineFormat()
        => Lines.All(l => !string.IsNullOrWhiteSpace(l))
            ? ValidationResult.Pass("LineFormat")
            : ValidationResult.Fail("LineFormat", "One or more lines are empty or whitespace.");
}

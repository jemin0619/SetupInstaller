using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Domain.Services;

/// <summary>
/// 여러 개의 IResourceValidator 를 조합해 하나의 ValidationResult 로 병합하는 검증기.
/// DI 컨테이너에서 IResourceValidator&lt;T&gt; 구현체들을 주입해 런타임에 규칙을 확장할 수 있다.
/// </summary>
public class CompositeValidator<T> : IResourceValidator<T> where T : IResource
{
    private readonly IReadOnlyList<IResourceValidator<T>> _validators;

    public CompositeValidator(IEnumerable<IResourceValidator<T>> validators)
    {
        _validators = validators.ToList().AsReadOnly();
    }

    public ValidationResult Validate(T resource)
        => ValidationResult.Merge(_validators.Select(v => v.Validate(resource)));
}

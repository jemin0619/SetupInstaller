using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

/// <summary>특정 리소스 타입에 대한 외부 검증 규칙 인터페이스.</summary>
public interface IResourceValidator<T> where T : IResource
{
    ValidationResult Validate(T resource);
}

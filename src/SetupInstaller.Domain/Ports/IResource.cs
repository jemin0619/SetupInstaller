using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

/// <summary>생성된 리소스의 공통 인터페이스.</summary>
public interface IResource
{
    bool IsReady { get; }
    IReadOnlyList<ValidationResult> Validate();
}

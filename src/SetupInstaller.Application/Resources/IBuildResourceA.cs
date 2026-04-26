using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>ResourceA 를 빌드하는 서비스 인터페이스.</summary>
public interface IBuildResourceA
{
    Task<ResourceA> BuildAsync(Domain.Entities.IOMap ioMap, CancellationToken cancellationToken = default);
}

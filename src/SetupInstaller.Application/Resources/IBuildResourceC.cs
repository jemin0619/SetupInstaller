using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>ResourceC 를 빌드하는 서비스 인터페이스.</summary>
public interface IBuildResourceC
{
    Task<ResourceC> BuildAsync(Domain.Entities.IOMap ioMap, CancellationToken cancellationToken = default);
}

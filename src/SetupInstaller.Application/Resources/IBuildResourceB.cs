using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>
/// ResourceB 를 빌드하는 서비스 인터페이스.
/// 빌드에 ResourceA 가 선행되어야 한다.
/// </summary>
public interface IBuildResourceB
{
    Task<ResourceB> BuildAsync(Domain.Entities.IOMap ioMap, ResourceA resourceA, CancellationToken cancellationToken = default);
}

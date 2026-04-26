using SetupInstaller.Domain.Entities.Resources;

namespace SetupInstaller.Application.Resources;

/// <summary>
/// ResourceD 를 빌드하는 서비스 인터페이스.
/// 빌드에 ResourceA 와 ResourceC 가 선행되어야 한다.
/// </summary>
public interface IBuildResourceD
{
    Task<ResourceD> BuildAsync(
        Domain.Entities.IOMap ioMap,
        ResourceA resourceA,
        ResourceC resourceC,
        CancellationToken cancellationToken = default);
}

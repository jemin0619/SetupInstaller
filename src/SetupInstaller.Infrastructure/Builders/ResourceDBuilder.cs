using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Builders;

/// <summary>
/// ResourceD 빌드 서비스 (스텁).
/// ResourceA 와 ResourceC 의 정보를 참조해 DB 조회 후 ResourceD 를 구성한다.
/// </summary>
public class ResourceDBuilder : IBuildResourceD
{
    private readonly IResourceRepository _repository;

    public ResourceDBuilder(IResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResourceD> BuildAsync(
        Domain.Entities.IOMap ioMap,
        ResourceA resourceA,
        ResourceC resourceC,
        CancellationToken cancellationToken = default)
    {
        // TODO: resourceA, resourceC 를 참조해 ResourceD 를 구성한다.

        await Task.CompletedTask;
        throw new NotImplementedException("ResourceD builder is not yet implemented.");
    }
}

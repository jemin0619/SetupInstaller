using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Builders;

/// <summary>ResourceC 빌드 서비스 (스텁).</summary>
public class ResourceCBuilder : IBuildResourceC
{
    private readonly IResourceRepository _repository;

    public ResourceCBuilder(IResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResourceC> BuildAsync(Domain.Entities.IOMap ioMap, CancellationToken cancellationToken = default)
    {
        // TODO: DB 조회 후 ResourceC 를 구성한다.

        await Task.CompletedTask;
        throw new NotImplementedException("ResourceC builder is not yet implemented.");
    }
}

using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Builders;

/// <summary>
/// ResourceB 빌드 서비스 (스텁).
/// ResourceA 의 정보를 토대로 DB 조회 후 ResourceB 를 구성한다.
/// </summary>
public class ResourceBBuilder : IBuildResourceB
{
    private readonly IResourceRepository _repository;

    public ResourceBBuilder(IResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResourceB> BuildAsync(
        Domain.Entities.IOMap ioMap,
        ResourceA resourceA,
        CancellationToken cancellationToken = default)
    {
        // TODO: resourceA 의 데이터를 참조해 ResourceB 를 구성한다.

        await Task.CompletedTask;
        throw new NotImplementedException("ResourceB builder is not yet implemented.");
    }
}

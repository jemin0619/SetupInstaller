using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Builders;

/// <summary>
/// ResourceA 빌드 서비스 (스텁).
/// IResourceRepository 를 통해 DB Join 쿼리를 수행하고 ResourceA 를 구성한다.
/// </summary>
public class ResourceABuilder : IBuildResourceA
{
    private readonly IResourceRepository _repository;

    public ResourceABuilder(IResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResourceA> BuildAsync(Domain.Entities.IOMap ioMap, CancellationToken cancellationToken = default)
    {
        // TODO: ioMap 의 데이터와 DB 조회 결과를 결합해 ResourceA.Rows 를 구성한다.
        //
        // 예시:
        //   var records = await _repository.QueryAsync(
        //       "ResourceA_Select",
        //       new Dictionary<string, object?> { ["ioMapId"] = GetId(ioMap) },
        //       cancellationToken);
        //   var rows = records.Select(r => BuildCsvRow(r)).ToList();
        //   return new ResourceA(rows);

        await Task.CompletedTask;
        throw new NotImplementedException("ResourceA builder is not yet implemented.");
    }
}

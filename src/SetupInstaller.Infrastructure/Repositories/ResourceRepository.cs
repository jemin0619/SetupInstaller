using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Repositories;

/// <summary>
/// IResourceRepository 구현체 (스텁).
/// queryName 에 따라 DB Join 쿼리를 실행하고 결과를 딕셔너리 목록으로 반환한다.
/// EF Core FromSqlRaw 또는 Dapper 등으로 구현한다.
/// </summary>
public class ResourceRepository : IResourceRepository
{
    // TODO: DB 컨텍스트를 생성자로 주입한다.

    public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
        string queryName,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        // TODO: queryName 을 SQL 또는 저장 프로시저로 매핑하고 parameters 를 바인딩해 실행한다.
        //
        // 예시 (Dapper):
        //   var sql = _queryMap[queryName];
        //   var result = await _connection.QueryAsync(sql, parameters);
        //   return result.Select(r => (IReadOnlyDictionary<string, object?>)
        //       ((IDictionary<string, object>)r).ToDictionary(kv => kv.Key, kv => (object?)kv.Value))
        //       .ToList();

        throw new NotImplementedException(
            "DB query execution is not yet implemented.");
    }
}

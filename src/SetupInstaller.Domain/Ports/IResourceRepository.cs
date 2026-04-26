namespace SetupInstaller.Domain.Ports;

/// <summary>
/// 리소스 빌드 시 복잡한 DB 조인 쿼리를 실행하는 포트.
/// queryName으로 Infrastructure에서 실제 SQL을 결정한다.
/// </summary>
public interface IResourceRepository
{
    Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
        string queryName,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default);
}

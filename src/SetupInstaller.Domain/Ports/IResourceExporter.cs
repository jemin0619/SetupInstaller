namespace SetupInstaller.Domain.Ports;

/// <summary>특정 리소스를 지정된 경로에 파일로 내보내는 포트.</summary>
public interface IResourceExporter<in T> where T : IResource
{
    Task ExportAsync(T resource, string outputPath, CancellationToken cancellationToken = default);
}

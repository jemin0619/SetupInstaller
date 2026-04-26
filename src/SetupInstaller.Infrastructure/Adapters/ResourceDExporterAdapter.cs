using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>ResourceD 를 TXT 파일로 내보내는 어댑터.</summary>
public class ResourceDExporterAdapter : IResourceExporter<ResourceD>
{
    public async Task ExportAsync(ResourceD resource, string outputPath, CancellationToken cancellationToken = default)
    {
        await File.WriteAllLinesAsync(outputPath, resource.Lines, cancellationToken);
    }
}

using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>ResourceC 를 CSV 파일로 내보내는 어댑터.</summary>
public class ResourceCExporterAdapter : IResourceExporter<ResourceC>
{
    public async Task ExportAsync(ResourceC resource, string outputPath, CancellationToken cancellationToken = default)
    {
        await File.WriteAllLinesAsync(outputPath, resource.Rows, cancellationToken);
    }
}

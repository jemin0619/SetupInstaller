using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>ResourceA 를 CSV 파일로 내보내는 어댑터.</summary>
public class ResourceAExporterAdapter : IResourceExporter<ResourceA>
{
    public async Task ExportAsync(ResourceA resource, string outputPath, CancellationToken cancellationToken = default)
    {
        await File.WriteAllLinesAsync(outputPath, resource.Rows, cancellationToken);
    }
}

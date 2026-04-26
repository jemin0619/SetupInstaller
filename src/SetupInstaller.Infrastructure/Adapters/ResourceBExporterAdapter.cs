using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>ResourceB 를 TXT 파일로 내보내는 어댑터.</summary>
public class ResourceBExporterAdapter : IResourceExporter<ResourceB>
{
    public async Task ExportAsync(ResourceB resource, string outputPath, CancellationToken cancellationToken = default)
    {
        await File.WriteAllLinesAsync(outputPath, resource.Lines, cancellationToken);
    }
}

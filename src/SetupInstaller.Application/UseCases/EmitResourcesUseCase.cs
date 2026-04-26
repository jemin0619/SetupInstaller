using SetupInstaller.Application.Resources;
using SetupInstaller.Domain.Entities.Resources;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.UseCases;

/// <summary>
/// Emit 단계 유즈케이스 - 사용자가 확인한 후 ResourcePlan 의 리소스들을 파일로 내보낸다.
/// 각 리소스의 출력 형식은 IResourceExporter&lt;T&gt; 구현체가 결정한다 (A·C → CSV, B·D → TXT).
/// </summary>
public class EmitResourcesUseCase
{
    private readonly IResourceExporter<ResourceA> _exporterA;
    private readonly IResourceExporter<ResourceB> _exporterB;
    private readonly IResourceExporter<ResourceC> _exporterC;
    private readonly IResourceExporter<ResourceD> _exporterD;
    private readonly ILogger<EmitResourcesUseCase> _logger;

    public EmitResourcesUseCase(
        IResourceExporter<ResourceA> exporterA,
        IResourceExporter<ResourceB> exporterB,
        IResourceExporter<ResourceC> exporterC,
        IResourceExporter<ResourceD> exporterD,
        ILogger<EmitResourcesUseCase> logger)
    {
        _exporterA = exporterA;
        _exporterB = exporterB;
        _exporterC = exporterC;
        _exporterD = exporterD;
        _logger = logger;
    }

    /// <summary>
    /// ResourcePlan 의 모든 리소스를 outputPath 아래에 내보낸다.
    /// </summary>
    public async Task ExecuteAsync(
        ResourcePlan plan,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Emitting resources to '{Path}'", outputPath);

        await _exporterA.ExportAsync(plan.ResourceA, Path.Combine(outputPath, "A.csv"), cancellationToken);
        _logger.LogDebug("Exported ResourceA");

        await _exporterB.ExportAsync(plan.ResourceB, Path.Combine(outputPath, "B.txt"), cancellationToken);
        _logger.LogDebug("Exported ResourceB");

        await _exporterC.ExportAsync(plan.ResourceC, Path.Combine(outputPath, "C.csv"), cancellationToken);
        _logger.LogDebug("Exported ResourceC");

        await _exporterD.ExportAsync(plan.ResourceD, Path.Combine(outputPath, "D.txt"), cancellationToken);
        _logger.LogDebug("Exported ResourceD");

        _logger.LogInformation("All resources emitted successfully.");
    }
}

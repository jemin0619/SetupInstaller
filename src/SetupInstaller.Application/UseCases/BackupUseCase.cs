using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.UseCases;

public class BackupUseCase
{
    private readonly IReadOnlyList<IBackupStep> _steps;
    private readonly ILogger<BackupUseCase> _logger;

    public BackupUseCase(IEnumerable<IBackupStep> steps, ILogger<BackupUseCase> logger)
    {
        _steps = steps.ToList().AsReadOnly();
        _logger = logger;
    }

    public async IAsyncEnumerable<(int StepIndex, StepResult Result)> ExecuteAsync(
        AppSettings settings,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < _steps.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Backup step {Index}/{Total}: {Name}", i + 1, _steps.Count, _steps[i].StepName);
            var result = await _steps[i].ExecuteAsync(settings, cancellationToken);
            yield return (i, result);
        }
    }
}

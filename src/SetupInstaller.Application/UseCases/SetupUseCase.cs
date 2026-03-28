using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.UseCases;

public class SetupUseCase
{
    private readonly IReadOnlyList<ISetupStep> _steps;
    private readonly ILogger<SetupUseCase> _logger;

    public SetupUseCase(IEnumerable<ISetupStep> steps, ILogger<SetupUseCase> logger)
    {
        _steps = steps.ToList().AsReadOnly();
        _logger = logger;
    }

    public IReadOnlyList<ISetupStep> Steps => _steps;

    public async IAsyncEnumerable<(int StepIndex, StepResult Result)> ExecuteAsync(
        AppSettings settings,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < _steps.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Setup step {Index}/{Total}: {Name}", i + 1, _steps.Count, _steps[i].StepName);
            var result = await _steps[i].ExecuteAsync(settings, cancellationToken);
            yield return (i, result);
        }
    }
}

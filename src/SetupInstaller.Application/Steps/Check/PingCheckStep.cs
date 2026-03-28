using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

public class PingCheckStep : ICheckStep
{
    private readonly IPingService _pingService;
    private readonly ILogger<PingCheckStep> _logger;

    public string StepName => "Ping Controller";

    public string GetDescription(AppSettings settings)
        => $"Sends a ping to the controller at '{settings.ControllerName}' to verify network connectivity.";

    public PingCheckStep(IPingService pingService, ILogger<PingCheckStep> logger)
    {
        _pingService = pingService;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: pinging {Host}", StepName, settings.ControllerName);
            var success = await _pingService.PingAsync(settings.ControllerName, settings.ControllerPassword, cancellationToken);
            return success
                ? StepResult.Success($"Ping to '{settings.ControllerName}' succeeded.")
                : StepResult.Failure($"Ping to '{settings.ControllerName}' failed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return StepResult.Failure($"Ping check error: {ex.Message}", ex);
        }
    }
}

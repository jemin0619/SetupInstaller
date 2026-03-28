using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

/// <summary>
/// Step 8: Reads the controller's network settings and returns
/// all network sessions (IPv4) in StepResult.Data.
/// </summary>
public class NetworkSessionReadStep : ICheckStep
{
    private readonly INetworkService _networkService;
    private readonly ILogger<NetworkSessionReadStep> _logger;

    public string StepName => "Network Session Read";

    public string GetDescription(AppSettings settings)
        => $"Connects to the controller at '{settings.ControllerName}' and retrieves all available network sessions (IPv4 addresses).";

    public NetworkSessionReadStep(INetworkService networkService, ILogger<NetworkSessionReadStep> logger)
    {
        _networkService = networkService;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: reading network sessions from '{Host}'", StepName, settings.ControllerName);

            var sessions = (await _networkService.GetNetworkSessionsAsync(settings.ControllerName, cancellationToken)).ToList();

            if (!sessions.Any())
                return StepResult.Warning("No network sessions found on controller.");

            return StepResult.Success($"Found {sessions.Count} network session(s).", data: sessions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return StepResult.Failure($"Network session read error: {ex.Message}", ex);
        }
    }
}

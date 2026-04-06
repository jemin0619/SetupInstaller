using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

/// <summary>
/// Step 7: Reads file D and resolves which combo box item should be selected
/// based on an INI config value and the configured mappings.
/// Returns the combo box item name in StepResult.Data.
/// </summary>
public class ComboBoxResolutionStep : ICheckStep
{
    private readonly IIniParser _iniParser;
    private readonly ComboBoxResolutionService _resolutionService;
    private readonly ILogger<ComboBoxResolutionStep> _logger;

    public string StepName => "ComboBox Resolution";

    public string GetDescription(AppSettings settings)
        => $"Reads the INI key [{settings.ComboBoxIniSection}] → {settings.ComboBoxIniKey} from file D at:\n{settings.FileDPath}\n\nMaps the value to the matching ComboBox item based on configured mappings.";

    public ComboBoxResolutionStep(IIniParser iniParser, ComboBoxResolutionService resolutionService, ILogger<ComboBoxResolutionStep> logger)
    {
        _iniParser = iniParser;
        _resolutionService = resolutionService;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: reading '{Path}'", StepName, settings.FileDPath);

            var configValue = _iniParser.GetValue(settings.FileDPath, settings.ComboBoxIniSection, settings.ComboBoxIniKey);
            if (configValue == null)
                return Task.FromResult(StepResult.Warning($"Key [{settings.ComboBoxIniSection}]{settings.ComboBoxIniKey} not found in file D."));

            var comboItem = _resolutionService.Resolve(configValue, settings.ComboBoxMappings);
            if (comboItem == null)
                return Task.FromResult(StepResult.Warning($"No mapping found for config value '{configValue}'."));

            return Task.FromResult(StepResult.Success(
                $"ComboBox item resolved: '{comboItem}'.",
                data: new ComboBoxResolutionResult(comboItem)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"ComboBox resolution error: {ex.Message}", ex));
        }
    }
}

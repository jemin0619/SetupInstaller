using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

public class IniFileValidationStep : ICheckStep
{
    private readonly IIniParser _iniParser;
    private readonly IniValidationService _validationService;
    private readonly ILogger<IniFileValidationStep> _logger;

    public string StepName => "INI File Validation";

    public string GetDescription(AppSettings settings)
    {
        var rulesInfo = settings.IniValidationRules.Count > 0
            ? $"\n\nValidation rules ({settings.IniValidationRules.Count}):\n" +
              string.Join("\n", settings.IniValidationRules.Select(r => $"  [{r.Section}] {r.Key} {r.Condition} '{r.Value}'"))
            : "\n\nNo validation rules configured.";
        return $"Validates INI file keys and values at:\n{settings.FileC_IniPath}{rulesInfo}";
    }

    public IniFileValidationStep(IIniParser iniParser, IniValidationService validationService, ILogger<IniFileValidationStep> logger)
    {
        _iniParser = iniParser;
        _validationService = validationService;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: validating '{Path}'", StepName, settings.FileC_IniPath);

            var iniData = _iniParser.Parse(settings.FileC_IniPath);
            var (isValid, failed) = _validationService.Validate(iniData, settings.IniValidationRules);

            if (isValid)
                return Task.FromResult(StepResult.Success("INI file validation passed."));

            var msg = "INI file validation failed: " + string.Join("; ", failed);
            return Task.FromResult(StepResult.Failure(msg));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"INI validation error: {ex.Message}", ex));
        }
    }
}

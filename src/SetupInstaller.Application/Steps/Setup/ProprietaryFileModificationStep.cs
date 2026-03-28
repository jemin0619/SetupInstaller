using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Setup;

public class ProprietaryFileModificationStep : ISetupStep
{
    private readonly IProprietaryFileEditor _editor;
    private readonly ILogger<ProprietaryFileModificationStep> _logger;

    public string StepName => "Proprietary File Modification";

    public string GetDescription(AppSettings settings)
        => $"Reads and updates the proprietary configuration file at:\n{settings.ProprietaryFilePath}\n\nSets Status = \"Configured\" and updates LastModified timestamp.";

    public ProprietaryFileModificationStep(IProprietaryFileEditor editor, ILogger<ProprietaryFileModificationStep> logger)
    {
        _editor = editor;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: modifying '{Path}'", StepName, settings.ProprietaryFilePath);

            var data = _editor.Read(settings.ProprietaryFilePath);

            // Business rule: mark as configured.
            data["Status"] = "Configured";
            data["LastModified"] = DateTime.Now.ToString("o");

            _editor.Write(settings.ProprietaryFilePath, data);
            return Task.FromResult(StepResult.Success($"Proprietary file modified: '{settings.ProprietaryFilePath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"Proprietary file modification error: {ex.Message}", ex));
        }
    }
}

using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

public class FileBValidationStep : ICheckStep
{
    private readonly IFileSystemService _fileSystem;
    private readonly FileValidationService _validationService;
    private readonly ILogger<FileBValidationStep> _logger;

    public string StepName => "File B Validation";

    public string GetDescription(AppSettings settings)
        => $"Validates the content of File B at:\n{settings.FileBPath}";

    public FileBValidationStep(IFileSystemService fileSystem, FileValidationService validationService, ILogger<FileBValidationStep> logger)
    {
        _fileSystem = fileSystem;
        _validationService = validationService;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: validating '{Path}'", StepName, settings.FileBPath);

            if (!_fileSystem.FileExists(settings.FileBPath))
                return Task.FromResult(StepResult.Failure($"File B not found: '{settings.FileBPath}'."));

            var content = _fileSystem.ReadAllText(settings.FileBPath);
            if (_validationService.IsFileValid(content))
                return Task.FromResult(StepResult.Success($"File B is valid: '{settings.FileBPath}'."));
            else
                return Task.FromResult(StepResult.Failure($"File B validation failed: '{settings.FileBPath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"File B validation error: {ex.Message}", ex));
        }
    }
}

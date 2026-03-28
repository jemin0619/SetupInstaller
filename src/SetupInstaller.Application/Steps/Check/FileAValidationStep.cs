using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

public class FileAValidationStep : ICheckStep
{
    private readonly IFileSystemService _fileSystem;
    private readonly FileValidationService _validationService;
    private readonly ILogger<FileAValidationStep> _logger;

    public string StepName => "File A Validation";

    public string GetDescription(AppSettings settings)
        => $"Validates the content of File A at:\n{settings.FileAPath}";

    public FileAValidationStep(IFileSystemService fileSystem, FileValidationService validationService, ILogger<FileAValidationStep> logger)
    {
        _fileSystem = fileSystem;
        _validationService = validationService;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: validating '{Path}'", StepName, settings.FileAPath);

            if (!_fileSystem.FileExists(settings.FileAPath))
                return Task.FromResult(StepResult.Failure($"File A not found: '{settings.FileAPath}'."));

            var content = _fileSystem.ReadAllText(settings.FileAPath);
            if (_validationService.IsFileValid(content))
                return Task.FromResult(StepResult.Success($"File A is valid: '{settings.FileAPath}'."));
            else
                return Task.FromResult(StepResult.Failure($"File A validation failed: '{settings.FileAPath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"File A validation error: {ex.Message}", ex));
        }
    }
}

using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

public class FileExistenceCheckStep : ICheckStep
{
    private readonly IFileSystemService _fileSystem;
    private readonly ILogger<FileExistenceCheckStep> _logger;

    public string StepName => "File Existence Check";

    public string GetDescription(AppSettings settings)
        => $"Checks whether the required file exists at:\n{settings.FileExistCheckPath}";

    public FileExistenceCheckStep(IFileSystemService fileSystem, ILogger<FileExistenceCheckStep> logger)
    {
        _fileSystem = fileSystem;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: checking '{Path}'", StepName, settings.FileExistCheckPath);
            if (_fileSystem.FileExists(settings.FileExistCheckPath))
                return Task.FromResult(StepResult.Success($"File exists: '{settings.FileExistCheckPath}'."));
            else
                return Task.FromResult(StepResult.Failure($"File not found: '{settings.FileExistCheckPath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"File existence check error: {ex.Message}", ex));
        }
    }
}

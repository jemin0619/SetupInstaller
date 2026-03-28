using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Setup;

public class FileMoveStep : ISetupStep
{
    private readonly IFileSystemService _fileSystem;
    private readonly ILogger<FileMoveStep> _logger;

    public string StepName => "File Move";

    public string GetDescription(AppSettings settings)
        => $"Moves the source file to the destination.\n\nSource:\n{settings.SourceFilePath}\n\nDestination:\n{settings.DestinationFilePath}";

    public FileMoveStep(IFileSystemService fileSystem, ILogger<FileMoveStep> logger)
    {
        _fileSystem = fileSystem;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: moving '{Source}' to '{Dest}'",
                StepName, settings.SourceFilePath, settings.DestinationFilePath);

            if (!_fileSystem.FileExists(settings.SourceFilePath))
                return Task.FromResult(StepResult.Failure($"Source file not found: '{settings.SourceFilePath}'."));

            _fileSystem.MoveFile(settings.SourceFilePath, settings.DestinationFilePath);
            return Task.FromResult(StepResult.Success($"File moved to '{settings.DestinationFilePath}'."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"File move error: {ex.Message}", ex));
        }
    }
}

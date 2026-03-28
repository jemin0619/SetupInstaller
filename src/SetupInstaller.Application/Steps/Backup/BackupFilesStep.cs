using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.Steps.Backup;

public sealed class BackupFilesStep : IBackupStep
{
    private readonly IZipArchiveService _zip;

    public BackupFilesStep(IZipArchiveService zip)
    {
        _zip = zip;
    }

    public string StepName => "Backup";

    public async Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(settings.BackupPath))
                return StepResult.Failure("BackupPath is empty. Please configure BackupPath in Settings.");

            if (settings.BackupItems is null || settings.BackupItems.Count == 0)
                return StepResult.Warning("BackupItems is empty. Nothing to back up.");

            Directory.CreateDirectory(settings.BackupPath);

            foreach (var item in settings.BackupItems)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(item.SourceDirectory) || !Directory.Exists(item.SourceDirectory))
                    return StepResult.Failure($"SourceDirectory not found: '{item.SourceDirectory}'");

                if (string.IsNullOrWhiteSpace(item.ArchiveFileName))
                    return StepResult.Failure("ArchiveFileName is empty.");

                var zipPath = Path.Combine(settings.BackupPath, item.ArchiveFileName);

                await _zip.CreateZipFromDirectoryAsync(
                    item.SourceDirectory,
                    zipPath,
                    overwrite: settings.BackupOverwriteIfExists,
                    cancellationToken);
            }

            return StepResult.Success($"Backup completed. Destination: {settings.BackupPath}", data: settings.BackupItems.Count);
        }
        catch (OperationCanceledException)
        {
            return StepResult.Warning("Backup canceled by user.");
        }
        catch (Exception ex)
        {
            return StepResult.Failure("Backup failed.", ex);
        }
    }
}

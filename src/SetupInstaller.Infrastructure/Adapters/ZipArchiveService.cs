using System.IO.Compression;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public sealed class ZipArchiveService : IZipArchiveService
{
    public Task CreateZipFromDirectoryAsync(
        string sourceDirectory,
        string destinationZipPath,
        bool overwrite,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var destDir = Path.GetDirectoryName(destinationZipPath);
            if (!string.IsNullOrEmpty(destDir))
                Directory.CreateDirectory(destDir);

            if (overwrite && File.Exists(destinationZipPath))
                File.Delete(destinationZipPath);
            else if (!overwrite && File.Exists(destinationZipPath))
                throw new IOException($"Destination zip already exists and overwrite is disabled: '{destinationZipPath}'");

            ZipFile.CreateFromDirectory(
                sourceDirectory,
                destinationZipPath,
                CompressionLevel.Optimal,
                includeBaseDirectory: true);
        }, cancellationToken);
    }
}

namespace SetupInstaller.Domain.Ports;

public interface IZipArchiveService
{
    Task CreateZipFromDirectoryAsync(
        string sourceDirectory,
        string destinationZipPath,
        bool overwrite,
        CancellationToken cancellationToken = default);
}

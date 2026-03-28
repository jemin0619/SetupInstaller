using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public class LocalFileSystemService : IFileSystemService
{
    public bool FileExists(string path) => File.Exists(path);

    public string ReadAllText(string path) => File.ReadAllText(path);

    public void WriteAllText(string path, string content) => File.WriteAllText(path, content);

    public void CopyFile(string source, string destination, bool overwrite = true)
        => File.Copy(source, destination, overwrite);

    public void MoveFile(string source, string destination)
    {
        if (File.Exists(destination))
            File.Delete(destination);
        File.Move(source, destination);
    }

    public string[] GetFilesInDirectory(string directory)
        => Directory.GetFiles(directory);

    public bool DirectoryExists(string path) => Directory.Exists(path);

    public void CreateDirectory(string path) => Directory.CreateDirectory(path);
}

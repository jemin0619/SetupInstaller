namespace SetupInstaller.Domain.Ports;

public interface IFileSystemService
{
    bool FileExists(string path);
    string ReadAllText(string path);
    void WriteAllText(string path, string content);
    void CopyFile(string source, string destination, bool overwrite = true);
    void MoveFile(string source, string destination);
    string[] GetFilesInDirectory(string directory);
    bool DirectoryExists(string path);
    void CreateDirectory(string path);
}

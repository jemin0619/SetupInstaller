namespace SetupInstaller.Domain.Ports;

public interface IProprietaryFileEditor
{
    /// <summary>Read the proprietary file into a string-keyed dictionary.</summary>
    Dictionary<string, string> Read(string filePath);

    /// <summary>Write back the modified data to the proprietary file.</summary>
    void Write(string filePath, Dictionary<string, string> data);
}

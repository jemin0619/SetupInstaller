namespace SetupInstaller.Domain.Ports;

public interface IIniParser
{
    Dictionary<string, Dictionary<string, string>> Parse(string filePath);
    void Write(string filePath, Dictionary<string, Dictionary<string, string>> data);
    string? GetValue(string filePath, string section, string key);
    void SetValue(string filePath, string section, string key, string value);
}

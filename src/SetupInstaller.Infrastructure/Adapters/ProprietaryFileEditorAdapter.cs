using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>
/// Simple proprietary file editor: key=value per line (no sections).
/// Replace this adapter with one matching your actual proprietary format.
/// </summary>
public class ProprietaryFileEditorAdapter : IProprietaryFileEditor
{
    public Dictionary<string, string> Read(string filePath)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;
            var idx = line.IndexOf('=');
            if (idx < 0) continue;
            result[line[..idx].Trim()] = line[(idx + 1)..].Trim();
        }
        return result;
    }

    public void Write(string filePath, Dictionary<string, string> data)
    {
        File.WriteAllLines(filePath, data.Select(kvp => $"{kvp.Key}={kvp.Value}"));
    }
}

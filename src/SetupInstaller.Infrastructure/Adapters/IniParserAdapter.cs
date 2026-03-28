using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>Simple INI parser that handles [Section] / Key=Value format.</summary>
public class IniParserAdapter : IIniParser
{
    public Dictionary<string, Dictionary<string, string>> Parse(string filePath)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        string currentSection = string.Empty;

        foreach (var rawLine in File.ReadAllLines(filePath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith(';') || line.StartsWith('#'))
                continue;

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                currentSection = line[1..^1].Trim();
                if (!result.ContainsKey(currentSection))
                    result[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            else
            {
                var idx = line.IndexOf('=');
                if (idx < 0) continue;
                var key = line[..idx].Trim();
                var value = line[(idx + 1)..].Trim();
                if (!result.ContainsKey(currentSection))
                    result[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                result[currentSection][key] = value;
            }
        }

        return result;
    }

    public void Write(string filePath, Dictionary<string, Dictionary<string, string>> data)
    {
        var lines = new List<string>();
        foreach (var section in data)
        {
            lines.Add($"[{section.Key}]");
            foreach (var kvp in section.Value)
                lines.Add($"{kvp.Key}={kvp.Value}");
            lines.Add(string.Empty);
        }
        File.WriteAllLines(filePath, lines);
    }

    public string? GetValue(string filePath, string section, string key)
    {
        var data = Parse(filePath);
        if (data.TryGetValue(section, out var sec) && sec.TryGetValue(key, out var val))
            return val;
        return null;
    }

    public void SetValue(string filePath, string section, string key, string value)
    {
        var data = Parse(filePath);
        if (!data.ContainsKey(section))
            data[section] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        data[section][key] = value;
        Write(filePath, data);
    }
}

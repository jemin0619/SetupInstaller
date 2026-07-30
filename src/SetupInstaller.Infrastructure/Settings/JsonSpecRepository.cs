using System.Text.Json;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Settings;

public class JsonSpecRepository : ISpecRepository
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonSpecRepository(string filePath = "spec.json")
    {
        _filePath = filePath;
    }

    public SpecData Load()
    {
        if (!File.Exists(_filePath))
            return new SpecData();

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<SpecData>(json, _options) ?? new SpecData();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new SpecData();
        }
    }

    public void Save(SpecData data)
    {
        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(_filePath, json);
    }
}

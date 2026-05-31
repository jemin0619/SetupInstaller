namespace SetupInstaller.Infrastructure.Persistence.Entities;

public class ComboBoxMappingRecord
{
    public string Id { get; set; } = string.Empty;
    public int AppSettingsId { get; set; }
    public string ConfigKey { get; set; } = string.Empty;
    public string RecognizedValue { get; set; } = string.Empty;
    public string MappedComboItem { get; set; } = string.Empty;

    public AppSettingsRecord AppSettings { get; set; } = null!;
}

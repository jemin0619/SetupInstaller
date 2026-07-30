namespace SetupInstaller.Infrastructure.Persistence.Entities;

public class IniValidationRuleRecord
{
    public string Id { get; set; } = string.Empty;
    public int AppSettingsId { get; set; }
    public string Section { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;

    public AppSettingsRecord AppSettings { get; set; } = null!;
}

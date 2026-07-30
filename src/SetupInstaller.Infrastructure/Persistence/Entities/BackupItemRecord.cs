namespace SetupInstaller.Infrastructure.Persistence.Entities;

public class BackupItemRecord
{
    public int Id { get; set; }
    public int AppSettingsId { get; set; }
    public string SourceDirectory { get; set; } = string.Empty;
    public string ArchiveFileName { get; set; } = string.Empty;

    public AppSettingsRecord AppSettings { get; set; } = null!;
}

using SetupInstaller.Domain.ValueObjects;

namespace SetupInstaller.Domain.Entities;

public class AppSettings
{
    // Controller (ping) settings
    public string ControllerName { get; set; } = string.Empty;
    public string ControllerPassword { get; set; } = string.Empty;

    // File paths
    public string FileExistCheckPath { get; set; } = string.Empty;
    public string FileAPath { get; set; } = string.Empty;
    public string FileBPath { get; set; } = string.Empty;
    public string FileC_IniPath { get; set; } = string.Empty;
    public string FileCsvPath { get; set; } = string.Empty;
    public string FileDPath { get; set; } = string.Empty;
    public string ComboBoxSourceDirectory { get; set; } = string.Empty;

    // Setup paths
    public string SourceFilePath { get; set; } = string.Empty;
    public string DestinationFilePath { get; set; } = string.Empty;
    public string XmlFilePath { get; set; } = string.Empty;
    public string ProprietaryFilePath { get; set; } = string.Empty;
    public string TargetFilePath { get; set; } = string.Empty;

    // Backup path
    public string BackupPath { get; set; } = string.Empty;
    public List<BackupItemSetting> BackupItems { get; set; } = new();
    public bool BackupOverwriteIfExists { get; set; } = true;

    // INI config key for combo box determination (Check step 7)
    public string ComboBoxIniSection { get; set; } = string.Empty;
    public string ComboBoxIniKey { get; set; } = string.Empty;

    // Remote PC info (per path/section)
    public RemotePcInfo? FileARemotePc { get; set; }
    public RemotePcInfo? FileBRemotePc { get; set; }
    public RemotePcInfo? FileCRemotePc { get; set; }
    public RemotePcInfo? FileDRemotePc { get; set; }
    public RemotePcInfo? ControllerRemotePc { get; set; }

    // INI validation rules
    public List<IniValidationRule> IniValidationRules { get; set; } = new();

    // ComboBox mappings
    public List<ComboBoxMapping> ComboBoxMappings { get; set; } = new();

    // CSV lookup
    public string CsvLookupKey { get; set; } = "10000";
}

namespace SetupInstaller.Infrastructure.Persistence.Entities;

/// <summary>AppSettings 테이블 (항상 단일 행, Id = 1)</summary>
public class AppSettingsRecord
{
    public int Id { get; set; }

    // Controller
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

    // Backup
    public string BackupPath { get; set; } = string.Empty;
    public bool BackupOverwriteIfExists { get; set; } = true;

    // INI combo key
    public string ComboBoxIniSection { get; set; } = string.Empty;
    public string ComboBoxIniKey { get; set; } = string.Empty;

    // CSV lookup key
    public string CsvLookupKey { get; set; } = "10000";

    // Remote PC: FileA
    public string? FileARemotePc_IpAddress { get; set; }
    public string? FileARemotePc_Account { get; set; }
    public string? FileARemotePc_Password { get; set; }

    // Remote PC: FileB
    public string? FileBRemotePc_IpAddress { get; set; }
    public string? FileBRemotePc_Account { get; set; }
    public string? FileBRemotePc_Password { get; set; }

    // Remote PC: FileC
    public string? FileCRemotePc_IpAddress { get; set; }
    public string? FileCRemotePc_Account { get; set; }
    public string? FileCRemotePc_Password { get; set; }

    // Remote PC: FileD
    public string? FileDRemotePc_IpAddress { get; set; }
    public string? FileDRemotePc_Account { get; set; }
    public string? FileDRemotePc_Password { get; set; }

    // Remote PC: Controller
    public string? ControllerRemotePc_IpAddress { get; set; }
    public string? ControllerRemotePc_Account { get; set; }
    public string? ControllerRemotePc_Password { get; set; }

    // Navigation
    public List<IniValidationRuleRecord> IniValidationRules { get; set; } = new();
    public List<ComboBoxMappingRecord> ComboBoxMappings { get; set; } = new();
    public List<BackupItemRecord> BackupItems { get; set; } = new();
}

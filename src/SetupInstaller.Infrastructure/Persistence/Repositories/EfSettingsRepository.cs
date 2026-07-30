using Microsoft.EntityFrameworkCore;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.ValueObjects;
using SetupInstaller.Infrastructure.Persistence.Entities;

namespace SetupInstaller.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core + SQLite 기반의 AppSettings 레포지토리.
/// AutoMapper를 사용하지 않고 수동으로 도메인 ↔ 영속 엔티티 변환.
/// </summary>
public class EfSettingsRepository : ISettingsRepository
{
    private readonly AppDbContext _context;
    private const int SingletonId = 1;

    public EfSettingsRepository(AppDbContext context)
    {
        _context = context;
    }

    public AppSettings Load()
    {
        var record = _context.AppSettings
            .Include(r => r.IniValidationRules)
            .Include(r => r.ComboBoxMappings)
            .Include(r => r.BackupItems)
            .FirstOrDefault(r => r.Id == SingletonId);

        return record is null ? new AppSettings() : ToDomain(record);
    }

    public void Save(AppSettings settings)
    {
        var existing = _context.AppSettings
            .Include(r => r.IniValidationRules)
            .Include(r => r.ComboBoxMappings)
            .Include(r => r.BackupItems)
            .FirstOrDefault(r => r.Id == SingletonId);

        if (existing is null)
        {
            var record = ToRecord(settings);
            record.Id = SingletonId;
            _context.AppSettings.Add(record);
        }
        else
        {
            // 스칼라 필드 업데이트
            ApplyScalars(existing, settings);

            // 컬렉션: 기존 항목 삭제 후 재삽입
            _context.IniValidationRules.RemoveRange(existing.IniValidationRules);
            _context.ComboBoxMappings.RemoveRange(existing.ComboBoxMappings);
            _context.BackupItems.RemoveRange(existing.BackupItems);

            existing.IniValidationRules = settings.IniValidationRules
                .Select(r => ToRecord(r, existing.Id)).ToList();
            existing.ComboBoxMappings = settings.ComboBoxMappings
                .Select(m => ToRecord(m, existing.Id)).ToList();
            existing.BackupItems = settings.BackupItems
                .Select(b => ToRecord(b, existing.Id)).ToList();
        }

        _context.SaveChanges();
    }

    // ── Record → Domain ───────────────────────────────────────────────────

    private static AppSettings ToDomain(AppSettingsRecord r) => new()
    {
        ControllerName           = r.ControllerName,
        ControllerPassword       = r.ControllerPassword,
        FileExistCheckPath       = r.FileExistCheckPath,
        FileAPath                = r.FileAPath,
        FileBPath                = r.FileBPath,
        FileC_IniPath            = r.FileC_IniPath,
        FileCsvPath              = r.FileCsvPath,
        FileDPath                = r.FileDPath,
        ComboBoxSourceDirectory  = r.ComboBoxSourceDirectory,
        SourceFilePath           = r.SourceFilePath,
        DestinationFilePath      = r.DestinationFilePath,
        XmlFilePath              = r.XmlFilePath,
        ProprietaryFilePath      = r.ProprietaryFilePath,
        TargetFilePath           = r.TargetFilePath,
        BackupPath               = r.BackupPath,
        BackupOverwriteIfExists  = r.BackupOverwriteIfExists,
        ComboBoxIniSection       = r.ComboBoxIniSection,
        ComboBoxIniKey           = r.ComboBoxIniKey,
        CsvLookupKey             = r.CsvLookupKey,
        FileARemotePc            = ToRemotePcInfo(r.FileARemotePc_IpAddress, r.FileARemotePc_Account, r.FileARemotePc_Password),
        FileBRemotePc            = ToRemotePcInfo(r.FileBRemotePc_IpAddress, r.FileBRemotePc_Account, r.FileBRemotePc_Password),
        FileCRemotePc            = ToRemotePcInfo(r.FileCRemotePc_IpAddress, r.FileCRemotePc_Account, r.FileCRemotePc_Password),
        FileDRemotePc            = ToRemotePcInfo(r.FileDRemotePc_IpAddress, r.FileDRemotePc_Account, r.FileDRemotePc_Password),
        ControllerRemotePc       = ToRemotePcInfo(r.ControllerRemotePc_IpAddress, r.ControllerRemotePc_Account, r.ControllerRemotePc_Password),
        IniValidationRules       = r.IniValidationRules.Select(ToDomain).ToList(),
        ComboBoxMappings         = r.ComboBoxMappings.Select(ToDomain).ToList(),
        BackupItems              = r.BackupItems.Select(ToDomain).ToList(),
    };

    private static RemotePcInfo? ToRemotePcInfo(string? ip, string? account, string? password) =>
        ip is null && account is null && password is null
            ? null
            : new RemotePcInfo
            {
                IpAddress = ip ?? string.Empty,
                Account   = account ?? string.Empty,
                Password  = password ?? string.Empty,
            };

    private static IniValidationRule ToDomain(IniValidationRuleRecord r) => new()
    {
        Id        = r.Id,
        Section   = r.Section,
        Key       = r.Key,
        Value     = r.Value,
        Condition = ParseCondition(r.Condition),
    };

    private static ComboBoxMapping ToDomain(ComboBoxMappingRecord r) => new()
    {
        Id              = r.Id,
        ConfigKey       = r.ConfigKey,
        RecognizedValue = r.RecognizedValue,
        MappedComboItem = r.MappedComboItem,
    };

    private static BackupItemSetting ToDomain(BackupItemRecord r) => new()
    {
        SourceDirectory  = r.SourceDirectory,
        ArchiveFileName  = r.ArchiveFileName,
    };

    // ── Domain → Record ───────────────────────────────────────────────────

    private static AppSettingsRecord ToRecord(AppSettings s)
    {
        var record = new AppSettingsRecord();
        ApplyScalars(record, s);
        return record;
    }

    private static void ApplyScalars(AppSettingsRecord r, AppSettings s)
    {
        r.ControllerName          = s.ControllerName;
        r.ControllerPassword      = s.ControllerPassword;
        r.FileExistCheckPath      = s.FileExistCheckPath;
        r.FileAPath               = s.FileAPath;
        r.FileBPath               = s.FileBPath;
        r.FileC_IniPath           = s.FileC_IniPath;
        r.FileCsvPath             = s.FileCsvPath;
        r.FileDPath               = s.FileDPath;
        r.ComboBoxSourceDirectory = s.ComboBoxSourceDirectory;
        r.SourceFilePath          = s.SourceFilePath;
        r.DestinationFilePath     = s.DestinationFilePath;
        r.XmlFilePath             = s.XmlFilePath;
        r.ProprietaryFilePath     = s.ProprietaryFilePath;
        r.TargetFilePath          = s.TargetFilePath;
        r.BackupPath              = s.BackupPath;
        r.BackupOverwriteIfExists = s.BackupOverwriteIfExists;
        r.ComboBoxIniSection      = s.ComboBoxIniSection;
        r.ComboBoxIniKey          = s.ComboBoxIniKey;
        r.CsvLookupKey            = s.CsvLookupKey;

        r.FileARemotePc_IpAddress       = s.FileARemotePc?.IpAddress;
        r.FileARemotePc_Account         = s.FileARemotePc?.Account;
        r.FileARemotePc_Password        = s.FileARemotePc?.Password;
        r.FileBRemotePc_IpAddress       = s.FileBRemotePc?.IpAddress;
        r.FileBRemotePc_Account         = s.FileBRemotePc?.Account;
        r.FileBRemotePc_Password        = s.FileBRemotePc?.Password;
        r.FileCRemotePc_IpAddress       = s.FileCRemotePc?.IpAddress;
        r.FileCRemotePc_Account         = s.FileCRemotePc?.Account;
        r.FileCRemotePc_Password        = s.FileCRemotePc?.Password;
        r.FileDRemotePc_IpAddress       = s.FileDRemotePc?.IpAddress;
        r.FileDRemotePc_Account         = s.FileDRemotePc?.Account;
        r.FileDRemotePc_Password        = s.FileDRemotePc?.Password;
        r.ControllerRemotePc_IpAddress  = s.ControllerRemotePc?.IpAddress;
        r.ControllerRemotePc_Account    = s.ControllerRemotePc?.Account;
        r.ControllerRemotePc_Password   = s.ControllerRemotePc?.Password;
    }

    private static IniValidationRuleRecord ToRecord(IniValidationRule r, int settingsId) => new()
    {
        Id            = r.Id,
        AppSettingsId = settingsId,
        Section       = r.Section,
        Key           = r.Key,
        Value         = r.Value,
        Condition     = r.Condition.ToString(),
    };

    private static ComboBoxMappingRecord ToRecord(ComboBoxMapping m, int settingsId) => new()
    {
        Id              = m.Id,
        AppSettingsId   = settingsId,
        ConfigKey       = m.ConfigKey,
        RecognizedValue = m.RecognizedValue,
        MappedComboItem = m.MappedComboItem,
    };

    private static BackupItemRecord ToRecord(BackupItemSetting b, int settingsId) => new()
    {
        AppSettingsId   = settingsId,
        SourceDirectory = b.SourceDirectory,
        ArchiveFileName = b.ArchiveFileName,
    };

    private static IniRuleCondition ParseCondition(string rawCondition)
    {
        // DB 전환 과정에서 Condition이 enum 이름("ShouldBe") 또는
        // 과거 숫자 값("0", "1")으로 저장되어 있을 수 있어 둘 다 허용한다.
        if (Enum.TryParse<IniRuleCondition>(rawCondition, ignoreCase: true, out var parsed))
            return parsed;

        if (int.TryParse(rawCondition, out var numeric)
            && Enum.IsDefined(typeof(IniRuleCondition), numeric))
        {
            return (IniRuleCondition)numeric;
        }

        // 알 수 없는 값은 기존 동작과 동일하게 ShouldBe로 처리한다.
        return IniRuleCondition.ShouldBe;
    }
}

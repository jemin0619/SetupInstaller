using System.Collections.ObjectModel;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.ValueObjects;

namespace SetupInstaller.Presentation.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private AppSettings _settings;

    public SettingsViewModel(AppSettings settings)
    {
        _settings = settings;
        IniValidationRules = new ObservableCollection<IniValidationRuleViewModel>(
            settings.IniValidationRules.Select(r => new IniValidationRuleViewModel(r)));
        ComboBoxMappings = new ObservableCollection<ComboBoxMappingViewModel>(
            settings.ComboBoxMappings.Select(m => new ComboBoxMappingViewModel(m)));

        AddIniRuleCommand = new Commands.RelayCommand(AddIniRule);
        RemoveIniRuleCommand = new Commands.RelayCommand<IniValidationRuleViewModel>(RemoveIniRule);
        AddComboMappingCommand = new Commands.RelayCommand(AddComboMapping);
        RemoveComboMappingCommand = new Commands.RelayCommand<ComboBoxMappingViewModel>(RemoveComboMapping);
    }

    // Controller settings
    public string ControllerName
    {
        get => _settings.ControllerName;
        set { _settings.ControllerName = value; OnPropertyChanged(); }
    }
    public string ControllerPassword
    {
        get => _settings.ControllerPassword;
        set { _settings.ControllerPassword = value; OnPropertyChanged(); }
    }

    // File paths
    public string FileExistCheckPath
    {
        get => _settings.FileExistCheckPath;
        set { _settings.FileExistCheckPath = value; OnPropertyChanged(); }
    }
    public string FileAPath
    {
        get => _settings.FileAPath;
        set { _settings.FileAPath = value; OnPropertyChanged(); }
    }
    public string FileBPath
    {
        get => _settings.FileBPath;
        set { _settings.FileBPath = value; OnPropertyChanged(); }
    }
    public string FileC_IniPath
    {
        get => _settings.FileC_IniPath;
        set { _settings.FileC_IniPath = value; OnPropertyChanged(); }
    }
    public string FileCsvPath
    {
        get => _settings.FileCsvPath;
        set { _settings.FileCsvPath = value; OnPropertyChanged(); }
    }
    public string FileDPath
    {
        get => _settings.FileDPath;
        set { _settings.FileDPath = value; OnPropertyChanged(); }
    }
    public string ComboBoxSourceDirectory
    {
        get => _settings.ComboBoxSourceDirectory;
        set { _settings.ComboBoxSourceDirectory = value; OnPropertyChanged(); }
    }
    public string BackupPath
    {
        get => _settings.BackupPath;
        set { _settings.BackupPath = value; OnPropertyChanged(); }
    }

    // Setup paths
    public string SourceFilePath
    {
        get => _settings.SourceFilePath;
        set { _settings.SourceFilePath = value; OnPropertyChanged(); }
    }
    public string DestinationFilePath
    {
        get => _settings.DestinationFilePath;
        set { _settings.DestinationFilePath = value; OnPropertyChanged(); }
    }
    public string XmlFilePath
    {
        get => _settings.XmlFilePath;
        set { _settings.XmlFilePath = value; OnPropertyChanged(); }
    }
    public string ProprietaryFilePath
    {
        get => _settings.ProprietaryFilePath;
        set { _settings.ProprietaryFilePath = value; OnPropertyChanged(); }
    }
    public string TargetFilePath
    {
        get => _settings.TargetFilePath;
        set { _settings.TargetFilePath = value; OnPropertyChanged(); }
    }

    // INI combo key
    public string ComboBoxIniSection
    {
        get => _settings.ComboBoxIniSection;
        set { _settings.ComboBoxIniSection = value; OnPropertyChanged(); }
    }
    public string ComboBoxIniKey
    {
        get => _settings.ComboBoxIniKey;
        set { _settings.ComboBoxIniKey = value; OnPropertyChanged(); }
    }

    // CSV lookup key
    public string CsvLookupKey
    {
        get => _settings.CsvLookupKey;
        set { _settings.CsvLookupKey = value; OnPropertyChanged(); }
    }

    // Remote PCs
    public RemotePcViewModel FileARemotePc { get; } = new();
    public RemotePcViewModel FileBRemotePc { get; } = new();
    public RemotePcViewModel FileCRemotePc { get; } = new();
    public RemotePcViewModel FileDRemotePc { get; } = new();

    // Dynamic rules
    public ObservableCollection<IniValidationRuleViewModel> IniValidationRules { get; }
    public ObservableCollection<ComboBoxMappingViewModel> ComboBoxMappings { get; }

    public Commands.RelayCommand AddIniRuleCommand { get; }
    public Commands.RelayCommand<IniValidationRuleViewModel> RemoveIniRuleCommand { get; }
    public Commands.RelayCommand AddComboMappingCommand { get; }
    public Commands.RelayCommand<ComboBoxMappingViewModel> RemoveComboMappingCommand { get; }

    private void AddIniRule()
    {
        var rule = new IniValidationRule();
        _settings.IniValidationRules.Add(rule);
        IniValidationRules.Add(new IniValidationRuleViewModel(rule));
    }

    private void RemoveIniRule(IniValidationRuleViewModel? vm)
    {
        if (vm == null) return;
        var rule = _settings.IniValidationRules.FirstOrDefault(r => r.Id == vm.Id);
        if (rule != null) _settings.IniValidationRules.Remove(rule);
        IniValidationRules.Remove(vm);
    }

    private void AddComboMapping()
    {
        var mapping = new ComboBoxMapping();
        _settings.ComboBoxMappings.Add(mapping);
        ComboBoxMappings.Add(new ComboBoxMappingViewModel(mapping));
    }

    private void RemoveComboMapping(ComboBoxMappingViewModel? vm)
    {
        if (vm == null) return;
        var mapping = _settings.ComboBoxMappings.FirstOrDefault(m => m.Id == vm.Id);
        if (mapping != null) _settings.ComboBoxMappings.Remove(mapping);
        ComboBoxMappings.Remove(vm);
    }

    public AppSettings GetSettings() => _settings;
}

public class RemotePcViewModel : ViewModelBase
{
    private string _ipAddress = string.Empty;
    private string _account = string.Empty;
    private string _password = string.Empty;

    public string IpAddress { get => _ipAddress; set => SetField(ref _ipAddress, value); }
    public string Account { get => _account; set => SetField(ref _account, value); }
    public string Password { get => _password; set => SetField(ref _password, value); }
}

public class IniValidationRuleViewModel : ViewModelBase
{
    private readonly IniValidationRule _rule;

    public IniValidationRuleViewModel(IniValidationRule rule) => _rule = rule;

    public string Id => _rule.Id;

    public string Section
    {
        get => _rule.Section;
        set { _rule.Section = value; OnPropertyChanged(); }
    }
    public string Key
    {
        get => _rule.Key;
        set { _rule.Key = value; OnPropertyChanged(); }
    }
    public string Value
    {
        get => _rule.Value;
        set { _rule.Value = value; OnPropertyChanged(); }
    }
    public IniRuleCondition Condition
    {
        get => _rule.Condition;
        set { _rule.Condition = value; OnPropertyChanged(); }
    }
    public IEnumerable<IniRuleCondition> Conditions => Enum.GetValues<IniRuleCondition>();
}

public class ComboBoxMappingViewModel : ViewModelBase
{
    private readonly ComboBoxMapping _mapping;

    public ComboBoxMappingViewModel(ComboBoxMapping mapping) => _mapping = mapping;

    public string Id => _mapping.Id;

    public string ConfigKey
    {
        get => _mapping.ConfigKey;
        set { _mapping.ConfigKey = value; OnPropertyChanged(); }
    }
    public string RecognizedValue
    {
        get => _mapping.RecognizedValue;
        set { _mapping.RecognizedValue = value; OnPropertyChanged(); }
    }
    public string MappedComboItem
    {
        get => _mapping.MappedComboItem;
        set { _mapping.MappedComboItem = value; OnPropertyChanged(); }
    }
}

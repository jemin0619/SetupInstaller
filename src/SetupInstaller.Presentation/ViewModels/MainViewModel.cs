using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Presentation.Commands;
using SetupInstaller.Presentation.Converters;

namespace SetupInstaller.Presentation.ViewModels;

public class StepStatusViewModel : ViewModelBase
{
    private StepStatus _status = StepStatus.Default;
    private string _message = string.Empty;

    public StepStatus Status
    {
        get => _status;
        set
        {
            SetField(ref _status, value);
            OnPropertyChanged(nameof(StatusBrush));
        }
    }

    public string Message { get => _message; set => SetField(ref _message, value); }

    public Brush StatusBrush => StepStatusToBrushConverter.Convert(_status);
}

public class NetworkSessionViewModel : ViewModelBase
{
    public string SessionName { get; set; } = string.Empty;
    public string IPv4Address { get; set; } = string.Empty;
}

public class MainViewModel : ViewModelBase
{
    private readonly CheckUseCase _checkUseCase;
    private readonly SetupUseCase _setupUseCase;
    private readonly BackupUseCase _backupUseCase;
    private readonly ISettingsRepository _settingsRepository;
    private readonly IFileSystemService _fileSystem;

    private AppSettings _settings;
    private string _nameText = string.Empty;
    private string _ipText = string.Empty;
    private string? _selectedComboItem;
    private NetworkSessionViewModel? _selectedNetworkSession;
    private bool _isBusy;

    public MainViewModel(
        CheckUseCase checkUseCase,
        SetupUseCase setupUseCase,
        BackupUseCase backupUseCase,
        ISettingsRepository settingsRepository,
        IFileSystemService fileSystem)
    {
        _checkUseCase = checkUseCase;
        _setupUseCase = setupUseCase;
        _backupUseCase = backupUseCase;
        _settingsRepository = settingsRepository;
        _fileSystem = fileSystem;

        _settings = _settingsRepository.Load();

        CheckSteps = new ObservableCollection<StepStatusViewModel>(
            Enumerable.Range(0, 8).Select(_ => new StepStatusViewModel()));
        SetupSteps = new ObservableCollection<StepStatusViewModel>(
            Enumerable.Range(0, 4).Select(_ => new StepStatusViewModel()));
        ComboBoxItems = new ObservableCollection<string>();
        NetworkSessions = new ObservableCollection<NetworkSessionViewModel>();

        BackupCommand = new RelayCommand(async () => await ExecuteBackupAsync(), () => !_isBusy);
        OpenSettingsCommand = new RelayCommand(OpenSettings, () => !_isBusy);
        CheckCommand = new RelayCommand(async () => await ExecuteCheckAsync(), () => !_isBusy);
        SetupCommand = new RelayCommand(async () => await ExecuteSetupAsync(), () => !_isBusy);

        LoadComboBoxItems();
    }

    // ── Properties ──────────────────────────────────────────────────────────

    public ObservableCollection<StepStatusViewModel> CheckSteps { get; }
    public ObservableCollection<StepStatusViewModel> SetupSteps { get; }
    public ObservableCollection<string> ComboBoxItems { get; }
    public ObservableCollection<NetworkSessionViewModel> NetworkSessions { get; }

    public string NameText { get => _nameText; set => SetField(ref _nameText, value); }
    public string IpText { get => _ipText; set => SetField(ref _ipText, value); }

    public string? SelectedComboItem
    {
        get => _selectedComboItem;
        set => SetField(ref _selectedComboItem, value);
    }

    public NetworkSessionViewModel? SelectedNetworkSession
    {
        get => _selectedNetworkSession;
        set
        {
            SetField(ref _selectedNetworkSession, value);
            if (value != null)
                IpText = value.IPv4Address;
        }
    }

    public bool IsBusy { get => _isBusy; private set => SetField(ref _isBusy, value); }

    // ── Commands ─────────────────────────────────────────────────────────────

    public ICommand BackupCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand CheckCommand { get; }
    public ICommand SetupCommand { get; }

    // ── Methods ──────────────────────────────────────────────────────────────

    private void LoadComboBoxItems()
    {
        ComboBoxItems.Clear();
        if (string.IsNullOrWhiteSpace(_settings.ComboBoxSourceDirectory)) return;
        if (!_fileSystem.DirectoryExists(_settings.ComboBoxSourceDirectory)) return;

        foreach (var file in _fileSystem.GetFilesInDirectory(_settings.ComboBoxSourceDirectory))
            ComboBoxItems.Add(Path.GetFileName(file));
    }

    private async Task ExecuteBackupAsync()
    {
        IsBusy = true;
        try
        {
            await foreach (var (_, result) in _backupUseCase.ExecuteAsync(_settings))
            {
                // Backup is a single-step use case; no boxes to update.
            }
        }
        finally { IsBusy = false; }
    }

    private async Task ExecuteCheckAsync()
    {
        IsBusy = true;

        // Reset all check steps
        foreach (var step in CheckSteps) { step.Status = StepStatus.Default; step.Message = string.Empty; }
        NetworkSessions.Clear();

        try
        {
            await foreach (var (index, result) in _checkUseCase.ExecuteAsync(_settings))
            {
                if (index < CheckSteps.Count)
                {
                    CheckSteps[index].Status = result.Status;
                    CheckSteps[index].Message = result.Message;
                }

                // Handle step-specific side effects
                switch (index)
                {
                    case 5: // CSV name step (index 5 = step 6)
                        if (result.Status == StepStatus.Success && result.Data is string name)
                            NameText = name;
                        break;

                    case 6: // ComboBox resolution step (index 6 = step 7)
                        if (result.Data is string comboItem)
                        {
                            if (!ComboBoxItems.Contains(comboItem))
                                ComboBoxItems.Add(comboItem);
                            SelectedComboItem = comboItem;
                        }
                        break;

                    case 7: // Network session step (index 7 = step 8)
                        if (result.Data is List<NetworkSession> sessions)
                        {
                            foreach (var s in sessions)
                                NetworkSessions.Add(new NetworkSessionViewModel { SessionName = s.SessionName, IPv4Address = s.IPv4Address });
                        }
                        break;
                }
            }
        }
        finally { IsBusy = false; }
    }

    private async Task ExecuteSetupAsync()
    {
        IsBusy = true;

        // Reset all setup steps
        foreach (var step in SetupSteps) { step.Status = StepStatus.Default; step.Message = string.Empty; }

        try
        {
            await foreach (var (index, result) in _setupUseCase.ExecuteAsync(_settings))
            {
                if (index < SetupSteps.Count)
                {
                    SetupSteps[index].Status = result.Status;
                    SetupSteps[index].Message = result.Message;
                }
            }
        }
        finally { IsBusy = false; }
    }

    private void OpenSettings()
    {
        var vm = new SettingsViewModel(_settings);
        var window = new Views.SettingsWindow(vm);
        if (window.ShowDialog() == true)
        {
            _settings = vm.GetSettings();
            _settingsRepository.Save(_settings);
            LoadComboBoxItems();
        }
    }
}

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
    private string _name = string.Empty;

    public string Name { get => _name; set => SetField(ref _name, value); }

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

    public ICommand? OpenDetailCommand { get; set; }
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
    private readonly ISpecRepository _specRepository;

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
        IFileSystemService fileSystem,
        ISpecRepository specRepository)
    {
        _checkUseCase = checkUseCase;
        _setupUseCase = setupUseCase;
        _backupUseCase = backupUseCase;
        _settingsRepository = settingsRepository;
        _fileSystem = fileSystem;
        _specRepository = specRepository;

        _settings = _settingsRepository.Load();

        var checkSteps = _checkUseCase.Steps;
        CheckSteps = new ObservableCollection<StepStatusViewModel>(
            Enumerable.Range(0, checkSteps.Count).Select(i =>
            {
                var vm = new StepStatusViewModel { Name = checkSteps[i].StepName };
                vm.OpenDetailCommand = new RelayCommand(
                    () => OpenCheckStepDetail(i, checkSteps[i], vm),
                    () => !_isBusy);
                return vm;
            }));

        var setupSteps = _setupUseCase.Steps;
        SetupSteps = new ObservableCollection<StepStatusViewModel>(
            Enumerable.Range(0, setupSteps.Count).Select(i =>
            {
                var vm = new StepStatusViewModel { Name = setupSteps[i].StepName };
                vm.OpenDetailCommand = new RelayCommand(
                    () => OpenSetupStepDetail(i, setupSteps[i], vm),
                    () => !_isBusy);
                return vm;
            }));

        ComboBoxItems = new ObservableCollection<string>();
        NetworkSessions = new ObservableCollection<NetworkSessionViewModel>();

        BackupCommand = new RelayCommand(async () => await ExecuteBackupAsync(), () => !_isBusy);
        OpenSettingsCommand = new RelayCommand(OpenSettings, () => !_isBusy);
        CheckCommand = new RelayCommand(async () => await ExecuteCheckAsync(), () => !_isBusy);
        SetupCommand = new RelayCommand(async () => await ExecuteSetupAsync(), () => !_isBusy);
        OpenSpecInputCommand = new RelayCommand(OpenSpecInput, () => !_isBusy);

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
    public ICommand OpenSpecInputCommand { get; }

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

                // Handle step-specific side effects based on result data type
                ApplyCheckStepSideEffects(result);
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

    private void OpenSpecInput()
    {
        var vm = new SpecInputViewModel(_specRepository);
        var window = new Views.SpecInputWindow(vm)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    private void OpenCheckStepDetail(int stepIndex, Domain.Ports.ICheckStep step, StepStatusViewModel stepVm)
    {
        var settings = _settings;
        var detailVm = new StepDetailViewModel(
            step.StepName,
            step.GetDescription(settings),
            stepVm.Status,
            stepVm.Message,
            async () =>
            {
                var result = await step.ExecuteAsync(settings);
                stepVm.Status = result.Status;
                stepVm.Message = result.Message;
                ApplyCheckStepSideEffects(result);
                return result;
            });

        var window = new Views.StepDetailWindow(detailVm)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    private void OpenSetupStepDetail(int stepIndex, Domain.Ports.ISetupStep step, StepStatusViewModel stepVm)
    {
        var settings = _settings;
        var detailVm = new StepDetailViewModel(
            step.StepName,
            step.GetDescription(settings),
            stepVm.Status,
            stepVm.Message,
            async () =>
            {
                var result = await step.ExecuteAsync(settings);
                stepVm.Status = result.Status;
                stepVm.Message = result.Message;
                return result;
            });

        var window = new Views.StepDetailWindow(detailVm)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    private void ApplyCheckStepSideEffects(StepResult result)
    {
        switch (result.Data)
        {
            case CsvNameResult csvName:
                if (result.Status == StepStatus.Success)
                    NameText = csvName.Name;
                break;

            case ComboBoxResolutionResult comboResult:
                if (!ComboBoxItems.Contains(comboResult.ComboItem))
                    ComboBoxItems.Add(comboResult.ComboItem);
                SelectedComboItem = comboResult.ComboItem;
                break;

            case List<NetworkSession> sessions:
                NetworkSessions.Clear();
                foreach (var s in sessions)
                    NetworkSessions.Add(new NetworkSessionViewModel { SessionName = s.SessionName, IPv4Address = s.IPv4Address });
                break;
        }
    }
}

using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SetupInstaller.Application.Steps.Backup;
using SetupInstaller.Application.Steps.Check;
using SetupInstaller.Application.Steps.Setup;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using SetupInstaller.Infrastructure.Adapters;
using SetupInstaller.Infrastructure.Settings;
using SetupInstaller.Presentation.ViewModels;
using SetupInstaller.Presentation.Services;

namespace SetupInstaller.Presentation;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    private void OnStartup(object sender, StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Logging
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        // Infrastructure adapters
        services.AddSingleton<IFileSystemService, LocalFileSystemService>();
        services.AddSingleton<IIniParser, IniParserAdapter>();
        services.AddSingleton<ICsvReader, CsvReaderAdapter>();
        services.AddSingleton<IXmlEditor, XmlEditorAdapter>();
        services.AddSingleton<IPingService, PingServiceAdapter>();
        services.AddSingleton<INetworkService, NetworkServiceAdapter>();
        services.AddSingleton<IProprietaryFileEditor, ProprietaryFileEditorAdapter>();
        services.AddSingleton<IZipArchiveService, ZipArchiveService>();
        services.AddSingleton<IMyRepository, MyRepositoryAdapter>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<ISettingsRepository>(_ => new JsonSettingsRepository("settings.json"));

        // Domain services
        services.AddSingleton<FileValidationService>();
        services.AddSingleton<IniValidationService>();
        services.AddSingleton<ComboBoxResolutionService>();
        services.AddSingleton<SetupRequirementsService>();

        // Check steps (order matters!)
        services.AddTransient<ICheckStep, PingCheckStep>();
        services.AddTransient<ICheckStep, FileExistenceCheckStep>();
        services.AddTransient<ICheckStep, FileAValidationStep>();
        services.AddTransient<ICheckStep, FileBValidationStep>();
        services.AddTransient<ICheckStep, IniFileValidationStep>();
        services.AddTransient<ICheckStep, CsvNameReadStep>();
        services.AddTransient<ICheckStep, ComboBoxResolutionStep>();
        services.AddTransient<ICheckStep, NetworkSessionReadStep>();

        // Setup steps (order matters!)
        services.AddTransient<ISetupStep, FileMoveStep>();
        services.AddTransient<ISetupStep, XmlModificationStep>();
        services.AddTransient<ISetupStep, ProprietaryFileModificationStep>();
        services.AddTransient<ISetupStep, AdditionalRequirementsStep>();

        // Backup steps
        services.AddTransient<IBackupStep, BackupFilesStep>();

        // Use cases
        services.AddTransient<CheckUseCase>();
        services.AddTransient<SetupUseCase>();
        services.AddTransient<BackupUseCase>();

        // ViewModels
        services.AddTransient<ISettingsViewModelFactory, SettingsViewModelFactory>();
        services.AddTransient<IStepDetailViewModelFactory, StepDetailViewModelFactory>();
        services.AddTransient<IManualInputDialogViewModelFactory, ManualInputDialogViewModelFactory>();
        services.AddTransient<MainViewModel>();

        // Views
        services.AddTransient<MainWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}

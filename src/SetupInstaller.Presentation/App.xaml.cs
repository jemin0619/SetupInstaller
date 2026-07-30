using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SetupInstaller.Application.Steps.Backup;
using SetupInstaller.Application.Steps.Check;
using SetupInstaller.Application.Steps.Setup;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using SetupInstaller.Infrastructure.Adapters;
using SetupInstaller.Infrastructure.Persistence;
using SetupInstaller.Infrastructure.Persistence.Repositories;
using SetupInstaller.Presentation.ViewModels;

namespace SetupInstaller.Presentation;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    private void OnStartup(object sender, StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // DB 스키마 자동 생성 (없으면 생성, 있으면 그대로 사용)
        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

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

        // EF Core – SQLite (installer.db는 실행 파일 옆에 생성)
        var dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "installer.db");
        services.AddDbContext<AppDbContext>(
            options => options.UseSqlite($"Data Source={dbPath}"),
            ServiceLifetime.Transient);

        // Infrastructure adapters
        services.AddSingleton<IFileSystemService, LocalFileSystemService>();
        services.AddSingleton<IIniParser, IniParserAdapter>();
        services.AddSingleton<ICsvReader, CsvReaderAdapter>();
        services.AddSingleton<IXmlEditor, XmlEditorAdapter>();
        services.AddSingleton<IPingService, PingServiceAdapter>();
        services.AddSingleton<INetworkService, NetworkServiceAdapter>();
        services.AddSingleton<IProprietaryFileEditor, ProprietaryFileEditorAdapter>();
        services.AddSingleton<IZipArchiveService, ZipArchiveService>();

        // EF Core 레포지토리 (Transient – DbContext 수명과 일치)
        services.AddTransient<ISettingsRepository, EfSettingsRepository>();
        services.AddTransient<ISpecRepository, EfSpecRepository>();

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

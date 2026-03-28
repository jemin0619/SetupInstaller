using FluentAssertions;
using Moq;
using SetupInstaller.Application.Steps.Backup;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Tests.Application;

public class BackupFilesStepTests
{
    private readonly Mock<IZipArchiveService> _zipMock = new();

    [Fact]
    public async Task ExecuteAsync_EmptyBackupPath_ReturnsFailure()
    {
        var step = new BackupFilesStep(_zipMock.Object);
        var settings = new AppSettings { BackupPath = string.Empty };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Failure);
        result.Message.Should().Contain("BackupPath");
    }

    [Fact]
    public async Task ExecuteAsync_NoBackupItems_ReturnsWarning()
    {
        var step = new BackupFilesStep(_zipMock.Object);
        var settings = new AppSettings { BackupPath = "/tmp/backup", BackupItems = new() };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Warning);
    }

    [Fact]
    public async Task ExecuteAsync_MissingSourceDirectory_ReturnsFailure()
    {
        var step = new BackupFilesStep(_zipMock.Object);
        var settings = new AppSettings
        {
            BackupPath = "/tmp/backup",
            BackupItems = new()
            {
                new BackupItemSetting
                {
                    SourceDirectory = "/nonexistent/path/that/does/not/exist",
                    ArchiveFileName = "test.zip"
                }
            }
        };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Failure);
        result.Message.Should().Contain("SourceDirectory not found");
    }

    [Fact]
    public async Task ExecuteAsync_ValidItems_CallsZipServiceAndReturnsSuccess()
    {
        var sourceDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var destDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(sourceDir);
        try
        {
            _zipMock
                .Setup(z => z.CreateZipFromDirectoryAsync(
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var step = new BackupFilesStep(_zipMock.Object);
            var settings = new AppSettings
            {
                BackupPath = destDir,
                BackupItems = new()
                {
                    new BackupItemSetting { SourceDirectory = sourceDir, ArchiveFileName = "backup.zip" }
                }
            };

            var result = await step.ExecuteAsync(settings);

            result.Status.Should().Be(StepStatus.Success);
            _zipMock.Verify(z => z.CreateZipFromDirectoryAsync(
                sourceDir,
                Path.Combine(destDir, "backup.zip"),
                true,
                It.IsAny<CancellationToken>()), Times.Once);
        }
        finally
        {
            Directory.Delete(sourceDir, recursive: true);
            if (Directory.Exists(destDir))
                Directory.Delete(destDir, recursive: true);
        }
    }

    [Fact]
    public async Task ExecuteAsync_Cancellation_ReturnsWarning()
    {
        var step = new BackupFilesStep(_zipMock.Object);
        var settings = new AppSettings { BackupPath = "/tmp/backup", BackupItems = new() { new BackupItemSetting() } };
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var result = await step.ExecuteAsync(settings, cts.Token);

        result.Status.Should().Be(StepStatus.Warning);
        result.Message.ToLower().Should().Contain("cancel");
    }
}

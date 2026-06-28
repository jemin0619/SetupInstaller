using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.Steps.Check;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Tests.Application;

public class ManualInputAndPersistStepTests
{
    [Fact]
    public async Task ExecuteAsync_DialogCanceled_ReturnsWarning()
    {
        var dialogService = new Mock<IDialogService>();
        dialogService
            .Setup(d => d.ShowManualInputDialogAsync(It.IsAny<ManualInputDialogRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ManualInputDialogResult?)null);

        var repository = new Mock<IMyRepository>();
        var step = new ManualInputAndPersistStep(dialogService.Object, repository.Object, NullLogger<ManualInputAndPersistStep>.Instance);

        var result = await step.ExecuteAsync(new AppSettings());

        result.Status.Should().Be(StepStatus.Warning);
        repository.Verify(r => r.SaveSelectedValueAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_DialogReturnsInput_StoresAndReturnsSuccess()
    {
        var dialogService = new Mock<IDialogService>();
        dialogService
            .Setup(d => d.ShowManualInputDialogAsync(It.IsAny<ManualInputDialogRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManualInputDialogResult { InputValue = "SampleValue" });

        var repository = new Mock<IMyRepository>();
        var step = new ManualInputAndPersistStep(dialogService.Object, repository.Object, NullLogger<ManualInputAndPersistStep>.Instance);

        var result = await step.ExecuteAsync(new AppSettings());

        result.Status.Should().Be(StepStatus.Success);
        result.Data.Should().BeOfType<ManualInputDialogResult>()
            .Which.InputValue.Should().Be("SampleValue");
        repository.Verify(r => r.SaveSelectedValueAsync("SampleValue", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_RepositoryNotImplemented_ReturnsWarning()
    {
        var dialogService = new Mock<IDialogService>();
        dialogService
            .Setup(d => d.ShowManualInputDialogAsync(It.IsAny<ManualInputDialogRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManualInputDialogResult { InputValue = "SampleValue" });

        var repository = new Mock<IMyRepository>();
        repository
            .Setup(r => r.SaveSelectedValueAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotImplementedException("not implemented"));

        var step = new ManualInputAndPersistStep(dialogService.Object, repository.Object, NullLogger<ManualInputAndPersistStep>.Instance);

        var result = await step.ExecuteAsync(new AppSettings());

        result.Status.Should().Be(StepStatus.Warning);
    }
}

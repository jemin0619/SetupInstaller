using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Xunit;

namespace SetupInstaller.Tests.Application;

public class CheckUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_AllStepsSucceed_YieldsAllSuccessResults()
    {
        var step1 = new Mock<ICheckStep>();
        step1.Setup(s => s.StepName).Returns("Step1");
        step1.Setup(s => s.ExecuteAsync(It.IsAny<AppSettings>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync(StepResult.Success("Step 1 OK"));

        var step2 = new Mock<ICheckStep>();
        step2.Setup(s => s.StepName).Returns("Step2");
        step2.Setup(s => s.ExecuteAsync(It.IsAny<AppSettings>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync(StepResult.Success("Step 2 OK"));

        var useCase = new CheckUseCase(
            new[] { step1.Object, step2.Object },
            NullLogger<CheckUseCase>.Instance);

        var results = new List<(int, StepResult)>();
        await foreach (var item in useCase.ExecuteAsync(new AppSettings()))
            results.Add(item);

        results.Should().HaveCount(2);
        results[0].Item1.Should().Be(0);
        results[0].Item2.Status.Should().Be(StepStatus.Success);
        results[1].Item1.Should().Be(1);
        results[1].Item2.Status.Should().Be(StepStatus.Success);
    }

    [Fact]
    public async Task ExecuteAsync_Cancellation_ThrowsOperationCanceled()
    {
        var step = new Mock<ICheckStep>();
        step.Setup(s => s.StepName).Returns("Step");
        step.Setup(s => s.ExecuteAsync(It.IsAny<AppSettings>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(StepResult.Success("OK"));

        var useCase = new CheckUseCase(
            new[] { step.Object },
            NullLogger<CheckUseCase>.Instance);

        var cts = new CancellationTokenSource();
        cts.Cancel();

        var act = async () =>
        {
            await foreach (var _ in useCase.ExecuteAsync(new AppSettings(), cts.Token)) { }
        };

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}

using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.Steps.Check;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Xunit;

namespace SetupInstaller.Tests.Application;

public class PingCheckStepTests
{
    [Fact]
    public async Task ExecuteAsync_PingSucceeds_ReturnsSuccess()
    {
        var pingService = new Mock<IPingService>();
        pingService.Setup(p => p.PingAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(true);

        var step = new PingCheckStep(pingService.Object, NullLogger<PingCheckStep>.Instance);
        var settings = new AppSettings { ControllerName = "192.168.1.1" };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Success);
    }

    [Fact]
    public async Task ExecuteAsync_PingFails_ReturnsFailure()
    {
        var pingService = new Mock<IPingService>();
        pingService.Setup(p => p.PingAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(false);

        var step = new PingCheckStep(pingService.Object, NullLogger<PingCheckStep>.Instance);
        var settings = new AppSettings { ControllerName = "unreachable" };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Failure);
    }

    [Fact]
    public async Task ExecuteAsync_ExceptionThrown_ReturnsFailure()
    {
        var pingService = new Mock<IPingService>();
        pingService.Setup(p => p.PingAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                   .ThrowsAsync(new Exception("Network error"));

        var step = new PingCheckStep(pingService.Object, NullLogger<PingCheckStep>.Instance);
        var settings = new AppSettings { ControllerName = "controller" };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Failure);
        result.Exception.Should().NotBeNull();
    }
}

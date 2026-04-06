using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SetupInstaller.Application.Steps.Check;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Domain.Services;
using Xunit;

namespace SetupInstaller.Tests.Application;

public class CsvNameReadStepTests
{
    [Fact]
    public async Task ExecuteAsync_RecordFound_ReturnsSuccessWithName()
    {
        var csvReader = new Mock<ICsvReader>();
        csvReader.Setup(r => r.ReadRecords(It.IsAny<string>()))
                 .Returns(new[]
                 {
                     new CsvRecord { ColumnA = "9999", ColumnB = "OtherName" },
                     new CsvRecord { ColumnA = "10000", ColumnB = "ExpectedName" }
                 });

        var step = new CsvNameReadStep(csvReader.Object, NullLogger<CsvNameReadStep>.Instance);
        var settings = new AppSettings { FileCsvPath = "test.csv" };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Success);
        result.Data.Should().BeOfType<CsvNameResult>()
            .Which.Name.Should().Be("ExpectedName");
    }

    [Fact]
    public async Task ExecuteAsync_RecordNotFound_ReturnsWarning()
    {
        var csvReader = new Mock<ICsvReader>();
        csvReader.Setup(r => r.ReadRecords(It.IsAny<string>()))
                 .Returns(new[] { new CsvRecord { ColumnA = "1", ColumnB = "SomeName" } });

        var step = new CsvNameReadStep(csvReader.Object, NullLogger<CsvNameReadStep>.Instance);
        var settings = new AppSettings { FileCsvPath = "test.csv" };

        var result = await step.ExecuteAsync(settings);

        result.Status.Should().Be(StepStatus.Warning);
    }
}

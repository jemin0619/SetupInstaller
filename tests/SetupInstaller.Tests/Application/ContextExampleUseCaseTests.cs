using FluentAssertions;
using SetupInstaller.Application.UseCases;

namespace SetupInstaller.Tests.Application;

public class ContextExampleUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_PassesDataAcrossSteps_AndBuildsFinalResult()
    {
        var useCase = new ContextExampleUseCase();

        var result = await useCase.ExecuteAsync("PLC-01", "data.csv");

        result.ControllerName.Should().Be("PLC-01");
        result.CsvPath.Should().Be("data.csv");
        result.ResolvedName.Should().Be("NAME_FROM_CSV");
        result.ResolvedCombo.Should().Be("COMBO_A");
        result.SummaryText.Should().Be("Controller=PLC-01, Name=NAME_FROM_CSV, Combo=COMBO_A");

        result.Warnings.Should().HaveCount(5);
        result.Warnings.Should().ContainInOrder(
            "Input initialized for controller 'PLC-01'.",
            "[PLC-01] data.csv check #0",
            "[PLC-01] data.csv check #1",
            "[PLC-01] data.csv check #2",
            "Summary generated with 4 warning(s) before finalization.");
    }
}

using FluentAssertions;
using SetupInstaller.Application.Steps.Context;
using SetupInstaller.Application.UseCases;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Tests.Application;

public class StepContextAndRunnerTests
{
    [Fact]
    public void Get_WhenValueMissing_ThrowsInvalidOperationException()
    {
        var context = new StepContext();

        var act = () => context.Get(ContextKeys.ControllerName);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Context value not assigned: ControllerName*");
    }

    [Fact]
    public void AddToList_WhenCalledMultipleTimes_AppendsAllItems()
    {
        var context = new StepContext();

        context.AddToList(ContextKeys.Warnings, "warning-1");
        context.AddToList(ContextKeys.Warnings, "warning-2");
        context.AddToList(ContextKeys.Warnings, "warning-3");

        context.Get(ContextKeys.Warnings).Should().Equal("warning-1", "warning-2", "warning-3");
    }

    [Fact]
    public async Task StepRunner_WhenRequiredInputMissing_ThrowsBeforeExecution()
    {
        var context = new StepContext();
        context.Set(ContextKeys.ControllerName, "PLC-01");

        var runner = new StepRunner();
        var step = new ResolveDataStep();

        var act = async () => await runner.RunAsync([step], context);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*missing required context key(s): CsvPath*");
    }

    [Fact]
    public async Task StepRunner_ResolveDataStep_SupportsMultipleInputsAndMultipleWrites()
    {
        var context = new StepContext();
        context.Set(ContextKeys.ControllerName, "PLC-01");
        context.Set(ContextKeys.CsvPath, "data.csv");

        var runner = new StepRunner();

        await runner.RunAsync([new ResolveDataStep()], context);

        context.Get(ContextKeys.ResolvedName).Should().Be("NAME_FROM_CSV");
        context.Get(ContextKeys.ResolvedCombo).Should().Be("COMBO_A");
        context.Get(ContextKeys.Warnings).Should().HaveCount(3);
        context.Get(ContextKeys.Warnings).Should().ContainInOrder(
            "[PLC-01] data.csv check #0",
            "[PLC-01] data.csv check #1",
            "[PLC-01] data.csv check #2");
    }
}

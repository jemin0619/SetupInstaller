using SetupInstaller.Application.Steps.Context;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.UseCases;

public sealed record ContextExampleResult(
    string ControllerName,
    string CsvPath,
    string ResolvedName,
    string ResolvedCombo,
    IReadOnlyList<string> Warnings,
    string SummaryText);

public sealed class ContextExampleUseCase
{
    private readonly StepRunner _stepRunner;

    public ContextExampleUseCase(StepRunner? stepRunner = null)
    {
        _stepRunner = stepRunner ?? new StepRunner();
    }

    public async Task<ContextExampleResult> ExecuteAsync(
        string controllerName,
        string csvPath,
        CancellationToken cancellationToken = default)
    {
        var context = new StepContext();

        IStep[] steps =
        [
            new InitializeInputStep(controllerName, csvPath),
            new ResolveDataStep(),
            new ComposeSummaryStep()
        ];

        await _stepRunner.RunAsync(steps, context, cancellationToken);

        return new ContextExampleResult(
            context.Get(ContextKeys.ControllerName),
            context.Get(ContextKeys.CsvPath),
            context.Get(ContextKeys.ResolvedName),
            context.Get(ContextKeys.ResolvedCombo),
            context.Get(ContextKeys.Warnings),
            context.Get(ContextKeys.SummaryText));
    }
}

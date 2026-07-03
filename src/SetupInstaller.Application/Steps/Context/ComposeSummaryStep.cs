using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.Steps.Context;

public sealed class ComposeSummaryStep : IStep
{
    public string Name => "Compose Summary";

    public IReadOnlyCollection<ContextKey> Requires =>
    [
        ContextKeys.ControllerName,
        ContextKeys.ResolvedName,
        ContextKeys.ResolvedCombo,
        ContextKeys.Warnings
    ];

    public IReadOnlyCollection<ContextKey> Produces =>
    [
        ContextKeys.Warnings,
        ContextKeys.SummaryText
    ];

    public Task ExecuteAsync(IReadContext read, IWriteContext write, CancellationToken cancellationToken = default)
    {
        var controller = read.Get(ContextKeys.ControllerName);
        var resolvedName = read.Get(ContextKeys.ResolvedName);
        var resolvedCombo = read.Get(ContextKeys.ResolvedCombo);
        var currentWarnings = read.Get(ContextKeys.Warnings);

        write.AddToList(ContextKeys.Warnings, $"Summary generated with {currentWarnings.Count} warning(s) before finalization.");
        write.Set(ContextKeys.SummaryText, $"Controller={controller}, Name={resolvedName}, Combo={resolvedCombo}");

        return Task.CompletedTask;
    }
}

using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.Steps.Context;

public sealed class ResolveDataStep : IStep
{
    private const int WarningCount = 3;

    public string Name => "Resolve Data";

    public IReadOnlyCollection<ContextKey> Requires =>
    [
        ContextKeys.ControllerName,
        ContextKeys.CsvPath
    ];

    public IReadOnlyCollection<ContextKey> Produces =>
    [
        ContextKeys.ResolvedName,
        ContextKeys.ResolvedCombo,
        ContextKeys.Warnings
    ];

    public Task ExecuteAsync(IReadContext read, IWriteContext write, CancellationToken cancellationToken = default)
    {
        var controller = read.Get(ContextKeys.ControllerName);
        var csvPath = read.Get(ContextKeys.CsvPath);

        for (int warningIndex = 0; warningIndex < WarningCount; warningIndex++)
        {
            write.AddToList(ContextKeys.Warnings, $"[{controller}] {csvPath} check #{warningIndex}");
        }

        write.Set(ContextKeys.ResolvedName, "NAME_FROM_CSV");
        write.Set(ContextKeys.ResolvedCombo, "COMBO_A");

        return Task.CompletedTask;
    }
}

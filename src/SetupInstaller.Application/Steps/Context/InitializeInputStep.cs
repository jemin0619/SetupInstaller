using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.Steps.Context;

public sealed class InitializeInputStep(string controllerName, string csvPath) : IStep
{
    public string Name => "Initialize Input";

    public IReadOnlyCollection<ContextKey> Requires => [];

    public IReadOnlyCollection<ContextKey> Produces =>
    [
        ContextKeys.ControllerName,
        ContextKeys.CsvPath,
        ContextKeys.Warnings
    ];

    public Task ExecuteAsync(IReadContext read, IWriteContext write, CancellationToken cancellationToken = default)
    {
        write.Set(ContextKeys.ControllerName, controllerName);
        write.Set(ContextKeys.CsvPath, csvPath);

        write.AddToList(ContextKeys.Warnings, $"Input initialized for controller '{controllerName}'.");

        return Task.CompletedTask;
    }
}

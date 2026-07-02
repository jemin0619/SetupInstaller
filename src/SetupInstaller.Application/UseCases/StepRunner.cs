using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Application.UseCases;

public sealed class StepRunner
{
    public async Task RunAsync(
        IEnumerable<IStep> steps,
        StepContext context,
        CancellationToken cancellationToken = default)
    {
        foreach (var step in steps)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var missingRequiredKeys = step.Requires
                .Where(requiredKey => !context.Has(requiredKey))
                .Select(requiredKey => requiredKey.Name)
                .ToArray();

            if (missingRequiredKeys.Length > 0)
            {
                throw new InvalidOperationException(
                    $"Step '{step.Name}' is missing required context key(s): {string.Join(", ", missingRequiredKeys)}");
            }

            await step.ExecuteAsync(context, context, cancellationToken);
        }
    }
}

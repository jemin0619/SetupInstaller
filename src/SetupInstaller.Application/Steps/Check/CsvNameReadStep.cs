using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace SetupInstaller.Application.Steps.Check;

/// <summary>
/// Step 6: Reads a CSV file, finds the record where ColumnA == "10000",
/// and returns ColumnB as the name value in StepResult.Data.
/// </summary>
public class CsvNameReadStep : ICheckStep
{
    private readonly ICsvReader _csvReader;
    private readonly ILogger<CsvNameReadStep> _logger;

    public string StepName => "CSV Name Read";

    public string GetDescription(AppSettings settings)
        => $"Reads the CSV file at:\n{settings.FileCsvPath}\n\nFinds the record where Column A = \"{settings.CsvLookupKey}\" and returns the corresponding name from Column B.";

    public CsvNameReadStep(ICsvReader csvReader, ILogger<CsvNameReadStep> logger)
    {
        _csvReader = csvReader;
        _logger = logger;
    }

    public Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Executing {StepName}: reading '{Path}'", StepName, settings.FileCsvPath);

            var records = _csvReader.ReadRecords(settings.FileCsvPath).ToList();
            var target = records.FirstOrDefault(r => r.ColumnA == settings.CsvLookupKey);

            if (target == null)
                return Task.FromResult(StepResult.Warning($"No record with ColumnA={settings.CsvLookupKey} found in CSV."));

            return Task.FromResult(StepResult.Success(
                $"Name retrieved: '{target.ColumnB}'.",
                data: new CsvNameResult(target.ColumnB)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {StepName}", StepName);
            return Task.FromResult(StepResult.Failure($"CSV name read error: {ex.Message}", ex));
        }
    }
}

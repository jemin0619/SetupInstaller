namespace SetupInstaller.Domain.Entities;

/// <summary>Data returned by the CSV name read step (Check step 6).</summary>
public sealed record CsvNameResult(string Name);

/// <summary>Data returned by the ComboBox resolution step (Check step 7).</summary>
public sealed record ComboBoxResolutionResult(string ComboItem);

using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public class CsvReaderAdapter : ICsvReader
{
    public IEnumerable<CsvRecord> ReadRecords(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        bool firstLine = true;
        foreach (var line in lines)
        {
            // Skip header row
            if (firstLine) { firstLine = false; continue; }

            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',', 2);
            yield return new CsvRecord
            {
                ColumnA = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                ColumnB = parts.Length > 1 ? parts[1].Trim() : string.Empty
            };
        }
    }
}

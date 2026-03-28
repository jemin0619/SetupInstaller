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

            // Simple quote-aware CSV split (handles "value,with,commas" style quoting)
            var parts = SplitCsvLine(line);
            yield return new CsvRecord
            {
                ColumnA = parts.Count > 0 ? parts[0].Trim() : string.Empty,
                ColumnB = parts.Count > 1 ? parts[1].Trim() : string.Empty
            };
        }
    }

    private static List<string> SplitCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new System.Text.StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result;
    }
}

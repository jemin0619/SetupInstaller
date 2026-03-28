using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface ICsvReader
{
    IEnumerable<CsvRecord> ReadRecords(string filePath);
}

using SetupInstaller.Application.IOMap;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.IOMap.Transformers;

/// <summary>IOMapType.C 용 원시 데이터 변환기.</summary>
public class RawDataTransformerC : IRawDataTransformer<IOMapC>
{
    public IOMapC Transform(IReadOnlyList<RawRow> rows)
    {
        var analogData = new List<AnalogDataC>();
        var ioData = new List<IODataC>();
        int ioId = 0;

        foreach (var row in rows)
        {
            var entries = row.Fields
                .Select(kv => new IOEntry(kv.Key, kv.Value))
                .ToList()
                .AsReadOnly();

            if (row.GetField("Type").Equals("Analog", StringComparison.OrdinalIgnoreCase))
                analogData.Add(new AnalogDataC(entries));
            else
                ioData.Add(new IODataC(++ioId, entries));
        }

        return new IOMapC(analogData.AsReadOnly(), ioData.AsReadOnly());
    }
}

using SetupInstaller.Application.IOMap;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.IOMap.Transformers;

/// <summary>IOMapType.B 용 원시 데이터 변환기.</summary>
public class RawDataTransformerB : IRawDataTransformer<IOMapB>
{
    public IOMapB Transform(IReadOnlyList<RawRow> rows)
    {
        var analogData = new List<AnalogDataB>();
        var ioData = new List<IODataB>();
        int ioId = 0;

        foreach (var row in rows)
        {
            var entries = row.Fields
                .Select(kv => new IOEntry(kv.Key, kv.Value))
                .ToList()
                .AsReadOnly();

            if (row.GetField("Type").Equals("Analog", StringComparison.OrdinalIgnoreCase))
                analogData.Add(new AnalogDataB(entries));
            else
                ioData.Add(new IODataB(++ioId, entries));
        }

        return new IOMapB(analogData.AsReadOnly(), ioData.AsReadOnly());
    }
}

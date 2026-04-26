using SetupInstaller.Application.IOMap;
using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.IOMap.Transformers;

/// <summary>
/// IOMapType.A 용 원시 데이터 변환기.
/// "Type" 필드가 "Analog"인 행은 AnalogDataA로, 나머지는 IODataA로 분류한다.
/// 실제 엑셀 구조에 맞게 분류 기준을 조정해야 한다.
/// </summary>
public class RawDataTransformerA : IRawDataTransformer<IOMapA>
{
    public IOMapA Transform(IReadOnlyList<RawRow> rows)
    {
        var analogData = new List<AnalogDataA>();
        var ioData = new List<IODataA>();
        int ioId = 0;

        foreach (var row in rows)
        {
            var entries = row.Fields
                .Select(kv => new IOEntry(kv.Key, kv.Value))
                .ToList()
                .AsReadOnly();

            if (row.GetField("Type").Equals("Analog", StringComparison.OrdinalIgnoreCase))
                analogData.Add(new AnalogDataA(entries));
            else
                ioData.Add(new IODataA(++ioId, entries));
        }

        return new IOMapA(analogData.AsReadOnly(), ioData.AsReadOnly());
    }
}

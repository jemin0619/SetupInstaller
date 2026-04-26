using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Application.IOMap;

/// <summary>
/// IOMapType에 맞는 IRawDataTransformer를 선택해 IOMap 도메인 모델을 생성하는 팩토리.
/// </summary>
public class IOMapFactory
{
    private readonly IRawDataTransformer<IOMapA> _transformerA;
    private readonly IRawDataTransformer<IOMapB> _transformerB;
    private readonly IRawDataTransformer<IOMapC> _transformerC;

    public IOMapFactory(
        IRawDataTransformer<IOMapA> transformerA,
        IRawDataTransformer<IOMapB> transformerB,
        IRawDataTransformer<IOMapC> transformerC)
    {
        _transformerA = transformerA;
        _transformerB = transformerB;
        _transformerC = transformerC;
    }

    public Domain.Entities.IOMap Create(IOMapType ioMapType, IReadOnlyList<RawRow> rows)
        => ioMapType switch
        {
            IOMapType.A => _transformerA.Transform(rows),
            IOMapType.B => _transformerB.Transform(rows),
            IOMapType.C => _transformerC.Transform(rows),
            _ => throw new ArgumentOutOfRangeException(nameof(ioMapType), ioMapType, null)
        };
}

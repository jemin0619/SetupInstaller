namespace SetupInstaller.Domain.Entities;

/// <summary>IOMapA/B/C 의 공통 기반 클래스.</summary>
public abstract class IOMap { }

public sealed class IOMapA : IOMap
{
    public IReadOnlyList<AnalogDataA> AnalogData { get; }
    public IReadOnlyList<IODataA> IOData { get; }

    public IOMapA(IReadOnlyList<AnalogDataA> analogData, IReadOnlyList<IODataA> ioData)
    {
        AnalogData = analogData;
        IOData = ioData;
    }
}

public sealed class IOMapB : IOMap
{
    public IReadOnlyList<AnalogDataB> AnalogData { get; }
    public IReadOnlyList<IODataB> IOData { get; }

    public IOMapB(IReadOnlyList<AnalogDataB> analogData, IReadOnlyList<IODataB> ioData)
    {
        AnalogData = analogData;
        IOData = ioData;
    }
}

public sealed class IOMapC : IOMap
{
    public IReadOnlyList<AnalogDataC> AnalogData { get; }
    public IReadOnlyList<IODataC> IOData { get; }

    public IOMapC(IReadOnlyList<AnalogDataC> analogData, IReadOnlyList<IODataC> ioData)
    {
        AnalogData = analogData;
        IOData = ioData;
    }
}

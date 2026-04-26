namespace SetupInstaller.Domain.Entities;

/// <summary>AnalogDataA/B/C 의 공통 기반 클래스.</summary>
public abstract class AnalogDataBase
{
    public IReadOnlyList<IOEntry> Data { get; }

    protected AnalogDataBase(IReadOnlyList<IOEntry> data)
    {
        Data = data;
    }
}

public sealed class AnalogDataA : AnalogDataBase
{
    public AnalogDataA(IReadOnlyList<IOEntry> data) : base(data) { }
}

public sealed class AnalogDataB : AnalogDataBase
{
    public AnalogDataB(IReadOnlyList<IOEntry> data) : base(data) { }
}

public sealed class AnalogDataC : AnalogDataBase
{
    public AnalogDataC(IReadOnlyList<IOEntry> data) : base(data) { }
}

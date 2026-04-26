namespace SetupInstaller.Domain.Entities;

/// <summary>IODataA/B/C 의 공통 기반 클래스.</summary>
public abstract class IODataBase
{
    public int Id { get; }
    public IReadOnlyList<IOEntry> Data { get; }

    protected IODataBase(int id, IReadOnlyList<IOEntry> data)
    {
        Id = id;
        Data = data;
    }
}

public sealed class IODataA : IODataBase
{
    public IODataA(int id, IReadOnlyList<IOEntry> data) : base(id, data) { }
}

public sealed class IODataB : IODataBase
{
    public IODataB(int id, IReadOnlyList<IOEntry> data) : base(id, data) { }
}

public sealed class IODataC : IODataBase
{
    public IODataC(int id, IReadOnlyList<IOEntry> data) : base(id, data) { }
}

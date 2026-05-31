namespace SetupInstaller.Infrastructure.Persistence.Entities;

/// <summary>
/// SpecItem 트리 노드. ParentId = null이면 루트 노드.
/// ValueKind: 0=String, 1=Integer, 2=Decimal, 3=Boolean
/// </summary>
public class SpecItemRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>실제 타입과 무관하게 항상 문자열로 저장</summary>
    public string RawValue { get; set; } = string.Empty;

    /// <summary>0=String, 1=Integer, 2=Decimal, 3=Boolean</summary>
    public int ValueKind { get; set; }

    public int? ParentId { get; set; }

    /// <summary>같은 부모 아래에서 순서 유지</summary>
    public int SortOrder { get; set; }

    public SpecItemRecord? Parent { get; set; }
    public List<SpecItemRecord> Children { get; set; } = new();
}

namespace SetupInstaller.Domain.Entities;

/// <summary>
/// 엑셀에서 읽어온 한 행의 원시 데이터.
/// key = ColumnDefinition.FieldName, value = 셀 값.
/// </summary>
public record RawRow(IReadOnlyDictionary<string, string> Fields)
{
    public string GetField(string fieldName)
        => Fields.TryGetValue(fieldName, out var value) ? value : string.Empty;
}

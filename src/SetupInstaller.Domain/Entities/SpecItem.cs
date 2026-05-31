namespace SetupInstaller.Domain.Entities;

public enum SpecValueKind
{
    String = 0,
    Integer = 1,
    Decimal = 2,
    Boolean = 3
}

public class SpecItem
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public SpecValueKind ValueKind { get; set; } = SpecValueKind.String;
    public List<SpecItem> Children { get; set; } = new();

    /// <summary>
    /// Value를 ValueKind에 따라 실제 타입으로 파싱하여 반환합니다.
    /// 파싱에 실패하면 원본 문자열을 반환합니다.
    /// </summary>
    public object GetTypedValue() => ValueKind switch
    {
        SpecValueKind.Integer  => int.TryParse(Value, out var i)          ? i : Value,
        SpecValueKind.Decimal  => decimal.TryParse(Value, System.Globalization.NumberStyles.Any,
                                      System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : Value,
        SpecValueKind.Boolean  => bool.TryParse(Value, out var b)         ? b : Value,
        _                      => Value
    };
}

public class SpecData
{
    public List<SpecItem> Items { get; set; } = new();
}

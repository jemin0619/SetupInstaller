namespace SetupInstaller.Domain.Entities;

/// <summary>
/// 사양 모델 - 어떤 IOMap 타입을 사용할지 결정하는 주체.
/// </summary>
public class Specification
{
    /// <summary>"TypeA", "TypeB", "TypeC" 중 하나.</summary>
    public string ModelType { get; init; } = string.Empty;

    public string Version { get; init; } = string.Empty;

    /// <summary>ModelType 문자열을 IOMapType 열거형으로 변환한다.</summary>
    public IOMapType ResolveIOMapType() => ModelType switch
    {
        "TypeA" => IOMapType.A,
        "TypeB" => IOMapType.B,
        _ => IOMapType.C
    };
}

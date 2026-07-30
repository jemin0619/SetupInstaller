using System.Globalization;
using System.Text.Json;

namespace SetupInstaller.Domain.Entities;

public class SpecItem
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public List<SpecItem> Children { get; set; } = new();

    /// <summary>
    /// 저장된 문자열 값을 요청 타입으로 파싱합니다.
    /// </summary>
    public T GetValueOrDefault<T>(T defaultValue = default!)
    {
        return TryGetValue<T>(out var parsed) ? parsed : defaultValue;
    }

    public bool TryGetValue<T>(out T value)
    {
        if (TryParse(typeof(T), out var parsed))
        {
            value = (T)parsed!;
            return true;
        }

        value = default!;
        return false;
    }

    private bool TryParse(Type targetType, out object? parsed)
    {
        var raw = Value ?? string.Empty;
        var nullableType = Nullable.GetUnderlyingType(targetType);
        var actualType = nullableType ?? targetType;

        if (actualType == typeof(string))
        {
            parsed = raw;
            return true;
        }

        if (actualType.IsEnum)
        {
            if (Enum.TryParse(actualType, raw, ignoreCase: true, out var enumValue))
            {
                parsed = enumValue;
                return true;
            }

            parsed = null;
            return false;
        }

        if (actualType == typeof(bool))
        {
            if (bool.TryParse(raw, out var value))
            {
                parsed = value;
                return true;
            }

            parsed = null;
            return false;
        }

        if (actualType == typeof(int))
        {
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                parsed = value;
                return true;
            }

            parsed = null;
            return false;
        }

        if (actualType == typeof(long))
        {
            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                parsed = value;
                return true;
            }

            parsed = null;
            return false;
        }

        if (actualType == typeof(double))
        {
            if (double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var value))
            {
                parsed = value;
                return true;
            }

            parsed = null;
            return false;
        }

        if (actualType == typeof(decimal))
        {
            if (decimal.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var value))
            {
                parsed = value;
                return true;
            }

            parsed = null;
            return false;
        }

        try
        {
            parsed = JsonSerializer.Deserialize(raw, actualType);
            return parsed is not null;
        }
        catch (JsonException)
        {
            parsed = null;
            return false;
        }
    }
}

public class SpecData
{
    public List<SpecItem> Items { get; set; } = new();
}

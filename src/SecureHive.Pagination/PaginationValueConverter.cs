using System.Collections;
using System.Globalization;
using System.Text.Json;

namespace SecureHive.Pagination;

/// <summary>
/// Converts untyped pagination request values to the strongly typed values required by generated query expressions.
/// </summary>
public static class PaginationValueConverter
{
    /// <summary>
    /// Converts a single value to the requested type.
    /// </summary>
    /// <typeparam name="TValue">The target value type.</typeparam>
    /// <param name="value">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static TValue Convert<TValue>(object? value) => (TValue)Convert(value, typeof(TValue))!;

    /// <summary>
    /// Converts a collection value to an array of the requested type.
    /// </summary>
    /// <typeparam name="TValue">The target element type.</typeparam>
    /// <param name="value">The collection value to convert.</param>
    /// <returns>The converted array.</returns>
    /// <exception cref="PaginationConfigurationException">Thrown when <paramref name="value"/> is not a collection.</exception>
    public static TValue[] ConvertArray<TValue>(object? value)
    {
        if (value is null)
        {
            throw new PaginationConfigurationException("Operator 'In' requires a collection value.");
        }

        if (value is JsonElement { ValueKind: JsonValueKind.Array } jsonArray)
        {
            return jsonArray.EnumerateArray().Select(item => Convert<TValue>(item)!).ToArray();
        }

        if (value is IEnumerable enumerable && value is not string)
        {
            return enumerable.Cast<object?>().Select(item => Convert<TValue>(item)!).ToArray();
        }

        throw new PaginationConfigurationException("Operator 'In' requires a collection value.");
    }

    private static object? Convert(object? value, Type type)
    {
        if (value is null)
        {
            return null;
        }

        var targetType = Nullable.GetUnderlyingType(type) ?? type;

        if (value is JsonElement json)
        {
            return ConvertJsonElement(json, targetType);
        }

        if (targetType.IsEnum)
        {
            return value is string text
                ? Enum.Parse(targetType, text, ignoreCase: true)
                : Enum.ToObject(targetType, value);
        }

        if (targetType == typeof(Guid))
        {
            return value is Guid guid ? guid : Guid.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!);
        }

        if (targetType == typeof(DateTimeOffset))
        {
            return value is DateTimeOffset dateTimeOffset
                ? dateTimeOffset
                : DateTimeOffset.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(DateTime))
        {
            return value is DateTime dateTime
                ? dateTime
                : DateTime.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(DateOnly))
        {
            return value is DateOnly dateOnly
                ? dateOnly
                : DateOnly.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(TimeOnly))
        {
            return value is TimeOnly timeOnly
                ? timeOnly
                : TimeOnly.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(TimeSpan))
        {
            return value is TimeSpan timeSpan
                ? timeSpan
                : TimeSpan.Parse(System.Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);
        }

        if (value is string stringValue)
        {
            return System.Convert.ChangeType(stringValue, targetType, CultureInfo.InvariantCulture);
        }

        return System.Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }

    private static object? ConvertJsonElement(JsonElement json, Type targetType)
    {
        if (json.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (json.ValueKind == JsonValueKind.String)
        {
            return Convert(json.GetString(), targetType);
        }

        if (targetType == typeof(string))
        {
            return json.GetString();
        }

        if (targetType == typeof(Guid))
        {
            return json.GetGuid();
        }

        if (targetType == typeof(DateTime))
        {
            return json.GetDateTime();
        }

        if (targetType == typeof(DateTimeOffset))
        {
            return json.GetDateTimeOffset();
        }

        if (targetType.IsEnum)
        {
            return Enum.ToObject(targetType, DeserializeJsonElement(json, Enum.GetUnderlyingType(targetType))!);
        }

        return DeserializeJsonElement(json, targetType);
    }

    private static object? DeserializeJsonElement(JsonElement json, Type targetType)
    {
        // Primitives use source-generated metadata; only custom types need reflection-based serialization.
        var typeInfo = PaginationJsonContext.Default.GetTypeInfo(targetType);
        return typeInfo is null
            ? json.Deserialize(targetType)
            : json.Deserialize(typeInfo);
    }
}

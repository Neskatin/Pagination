using System.Text.Json;
using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(PaginationValueConverter))]
[TestSubject(typeof(PaginationJsonContext))]
public sealed class PaginationValueConverterTests
{
    [Fact]
    public void Convert_JsonPrimitiveValues_ReturnsTypedValues()
    {
        // Arrange
        var number = Parse("42");
        var fraction = Parse("1.5");

        // Act & Assert
        Assert.True(PaginationValueConverter.Convert<bool>(Parse("true")));
        Assert.Equal((byte)42, PaginationValueConverter.Convert<byte>(number));
        Assert.Equal((sbyte)42, PaginationValueConverter.Convert<sbyte>(number));
        Assert.Equal((short)42, PaginationValueConverter.Convert<short>(number));
        Assert.Equal((ushort)42, PaginationValueConverter.Convert<ushort>(number));
        Assert.Equal(42, PaginationValueConverter.Convert<int>(number));
        Assert.Equal(42, PaginationValueConverter.Convert<int?>(number));
        Assert.Equal(42u, PaginationValueConverter.Convert<uint>(number));
        Assert.Equal(42L, PaginationValueConverter.Convert<long>(number));
        Assert.Equal(42UL, PaginationValueConverter.Convert<ulong>(number));
        Assert.Equal(1.5f, PaginationValueConverter.Convert<float>(fraction));
        Assert.Equal(1.5d, PaginationValueConverter.Convert<double>(fraction));
        Assert.Equal(1.5m, PaginationValueConverter.Convert<decimal>(fraction));
    }

    [Theory]
    [InlineData(typeof(bool))]
    [InlineData(typeof(byte))]
    [InlineData(typeof(sbyte))]
    [InlineData(typeof(short))]
    [InlineData(typeof(ushort))]
    [InlineData(typeof(int))]
    [InlineData(typeof(uint))]
    [InlineData(typeof(long))]
    [InlineData(typeof(ulong))]
    [InlineData(typeof(float))]
    [InlineData(typeof(double))]
    [InlineData(typeof(decimal))]
    public void GetTypeInfo_PrimitiveType_ReturnsSourceGeneratedMetadata(Type type)
    {
        // Arrange
        var context = PaginationJsonContext.Default;

        // Act
        var typeInfo = context.GetTypeInfo(type);

        // Assert
        Assert.NotNull(typeInfo);
    }

    [Fact]
    public void Convert_JsonDateAndTimeStrings_ReturnsTypedValues()
    {
        // Arrange
        var date = Parse("\"2024-02-14\"");
        var time = Parse("\"08:30:15\"");
        var duration = Parse("\"1.02:30:00\"");

        // Act
        var dateResult = PaginationValueConverter.Convert<DateOnly>(date);
        var timeResult = PaginationValueConverter.Convert<TimeOnly>(time);
        var durationResult = PaginationValueConverter.Convert<TimeSpan>(duration);

        // Assert
        Assert.Equal(new DateOnly(2024, 2, 14), dateResult);
        Assert.Equal(new TimeOnly(8, 30, 15), timeResult);
        Assert.Equal(new TimeSpan(1, 2, 30, 0), durationResult);
    }

    [Fact]
    public void Convert_TypedDateAndTimeValues_ReturnsSameValues()
    {
        // Arrange
        var date = new DateOnly(2024, 2, 14);
        var time = new TimeOnly(8, 30, 15);
        var duration = new TimeSpan(1, 2, 30, 0);

        // Act
        var dateResult = PaginationValueConverter.Convert<DateOnly?>(date);
        var timeResult = PaginationValueConverter.Convert<TimeOnly?>(time);
        var durationResult = PaginationValueConverter.Convert<TimeSpan?>(duration);

        // Assert
        Assert.Equal(date, dateResult);
        Assert.Equal(time, timeResult);
        Assert.Equal(duration, durationResult);
    }

    [Fact]
    public void ConvertArray_JsonDateStrings_ReturnsTypedValues()
    {
        // Arrange
        var value = Parse("""["2024-02-14","2024-03-01"]""");

        // Act
        var result = PaginationValueConverter.ConvertArray<DateOnly>(value);

        // Assert
        Assert.Equal([new DateOnly(2024, 2, 14), new DateOnly(2024, 3, 1)], result);
    }

    [Fact]
    public void Convert_JsonObjectForCustomType_ReturnsDeserializedValue()
    {
        // Arrange
        var value = Parse("""{"Amount":5}""");

        // Act
        var result = PaginationValueConverter.Convert<CustomValue>(value);

        // Assert
        Assert.Equal(new CustomValue(5), result);
    }

    [Fact]
    public void Convert_JsonNumberOutOfRange_ThrowsJsonException()
    {
        // Arrange
        var value = Parse("300");

        // Act
        var exception = Record.Exception(() => PaginationValueConverter.Convert<byte>(value));

        // Assert
        Assert.IsType<JsonException>(exception);
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private sealed record CustomValue(int Amount);
}

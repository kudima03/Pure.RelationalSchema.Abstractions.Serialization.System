using System.Text.Json;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

public sealed record ColumnTypeConverterTests
{
    public static TheoryData<Type> ColumnTypes()
    {
        TheoryData<Type> types = [];

        foreach (IColumnType columnType in Samples.ColumnTypes())
        {
            types.Add(columnType.GetType());
        }

        return types;
    }

    private static FakeColumnType Foreign()
    {
        return new FakeColumnType(new String("uuid"), new String("note"));
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfacesAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column-types", options),
            JsonSerializer.Serialize<IEnumerable<IColumnType>>(
                Samples.ColumnTypes(),
                Samples.Options(options)
            )
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectsAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column-types", options),
            JsonSerializer.Serialize<IEnumerable<object>>(
                Samples.ColumnTypes(),
                Samples.Options(options)
            )
        );
    }

    [Theory]
    [MemberData(nameof(ColumnTypes))]
    public void WritesRuntimeTypeAsName(Type type)
    {
        IColumnType columnType = (IColumnType)Activator.CreateInstance(type)!;

        Assert.Equal(
            $"\"{columnType.Name.TextValue}\"",
            JsonSerializer.Serialize(columnType, type, Samples.DefaultOptions())
        );
    }

    [Fact]
    public void WritesForeignImplementationAsName()
    {
        Assert.Equal(
            "\"uuid\"",
            JsonSerializer.Serialize(Foreign(), Samples.DefaultOptions())
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<IColumnType>(new UuidColumnType()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new Holder<UuidColumnType>(new UuidColumnType()),
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeColumnType>(Foreign()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<object>(new UuidColumnType()), options)
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void ReadsInterfaces(string options)
    {
        Assert.Equal(
            Samples.ColumnTypes().Select(x => x.Name.TextValue),
            JsonSerializer
                .Deserialize<IEnumerable<IColumnType>>(
                    Golden.Json("column-types", options),
                    Samples.Options(options)
                )!
                .Select(x => x.Name.TextValue)
        );
    }

    [Theory]
    [MemberData(nameof(ColumnTypes))]
    public void ReadsImplementation(Type type)
    {
        IColumnType columnType = (IColumnType)Activator.CreateInstance(type)!;

        Assert.IsType(
            type,
            JsonSerializer.Deserialize(
                $"\"{columnType.Name.TextValue}\"",
                type,
                Samples.DefaultOptions()
            )
        );
    }

    [Fact]
    public void ThrowsOnReadOfAnotherImplementation()
    {
        JsonException exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<StringColumnType>(
                "\"int\"",
                Samples.DefaultOptions()
            )
        );

        Assert.Equal("Unable to deserialize IColumnType", exception.Message);
    }

    [Fact]
    public void ThrowsOnReadOfUnknownName()
    {
        JsonException exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<IColumnType>(
                "\"unknown\"",
                Samples.DefaultOptions()
            )
        );

        Assert.Equal("Unable to deserialize IColumnType", exception.Message);
    }

    [Fact]
    public void ThrowsOnReadAsForeignImplementation()
    {
        NotSupportedException exception = Assert.Throws<NotSupportedException>(() =>
            JsonSerializer.Deserialize<FakeColumnType>(
                "\"uuid\"",
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeColumnType)}: read IColumnType or one of its types.",
            exception.Message
        );
    }

    [Theory]
    [MemberData(nameof(ColumnTypes))]
    [InlineData(typeof(IColumnType))]
    [InlineData(typeof(FakeColumnType))]
    public void ConvertsInterfaceAndImplementations(Type type)
    {
        Assert.True(new ColumnTypeConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(IColumn))]
    [InlineData(typeof(IEnumerable<IColumnType>))]
    public void DoesNotConvertOtherTypes(Type type)
    {
        Assert.False(new ColumnTypeConverter().CanConvert(type));
    }
}

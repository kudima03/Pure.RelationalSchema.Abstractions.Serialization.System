using System.Text.Json;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using Column = RelationalSchema.Column.Column;

public sealed record ColumnConverterTests
{
    private static FakeColumn Foreign()
    {
        return new FakeColumn(new String("id"), new UuidColumnType(), new String("note"));
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfaceAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize<IColumn>(Samples.Column(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize(Samples.Column(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize<object>(Samples.Column(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize(Foreign(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize<object>(Foreign(), Samples.Options(options))
        );
    }

    [Fact]
    public void WritesRuntimeTypesInCollections()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize<IColumn[]>(
            [Samples.Column(), Samples.Column()],
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new[] { Samples.Column(), Samples.Column() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new List<FakeColumn> { Foreign(), Foreign() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new object[] { Samples.Column(), Foreign() },
                options
            )
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<IColumn>(Samples.Column()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<Column>(Samples.Column()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeColumn>(Foreign()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<object>(Foreign()), options)
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void ReadsInterface(string options)
    {
        JsonSerializerOptions serializerOptions = Samples.Options(options);

        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<IColumn>(
                    Golden.Json("column", options),
                    serializerOptions
                ),
                serializerOptions
            )
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void ReadsImplementation(string options)
    {
        JsonSerializerOptions serializerOptions = Samples.Options(options);

        Assert.Equal(
            Golden.Json("column", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<Column>(
                    Golden.Json("column", options),
                    serializerOptions
                ),
                serializerOptions
            )
        );
    }

    [Fact]
    public void ThrowsOnReadAsForeignImplementation()
    {
        NotSupportedException exception = Assert.Throws<NotSupportedException>(() =>
            JsonSerializer.Deserialize<FakeColumn>(
                Golden.Json("column", "default"),
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeColumn)}: read IColumn or Column.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(typeof(IColumn))]
    [InlineData(typeof(FakeColumn))]
    public void ConvertsInterfaceAndForeignImplementations(Type type)
    {
        Assert.True(new ColumnConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(Column))]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(ITable))]
    [InlineData(typeof(IEnumerable<IColumn>))]
    public void DoesNotConvertOwnRecordAndOtherTypes(Type type)
    {
        Assert.False(new ColumnConverter().CanConvert(type));
    }
}

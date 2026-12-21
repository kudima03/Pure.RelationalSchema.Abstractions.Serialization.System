using System.Text.Json;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Abstractions.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using Table = RelationalSchema.Table.Table;

public sealed record TableConverterTests
{
    private static FakeTable Foreign()
    {
        Table table = Samples.Table();

        return new FakeTable(
            table.Name,
            table.Columns,
            table.Indexes,
            new String("note")
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfaceAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("table", options),
            JsonSerializer.Serialize<ITable>(Samples.Table(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("table", options),
            JsonSerializer.Serialize(Samples.Table(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("table", options),
            JsonSerializer.Serialize<object>(Samples.Table(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("table", options),
            JsonSerializer.Serialize(Foreign(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("table", options),
            JsonSerializer.Serialize<object>(Foreign(), Samples.Options(options))
        );
    }

    [Fact]
    public void WritesRuntimeTypesInCollections()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize<ITable[]>(
            [Samples.Table(), Samples.Table()],
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new[] { Samples.Table(), Samples.Table() }, options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new List<FakeTable> { Foreign(), Foreign() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new object[] { Samples.Table(), Foreign() }, options)
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<ITable>(Samples.Table()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<Table>(Samples.Table()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeTable>(Foreign()), options)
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
            Golden.Json("table", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<ITable>(
                    Golden.Json("table", options),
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
            Golden.Json("table", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<Table>(
                    Golden.Json("table", options),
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
            JsonSerializer.Deserialize<FakeTable>(
                Golden.Json("table", "default"),
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeTable)}: read ITable or Table.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(typeof(ITable))]
    [InlineData(typeof(FakeTable))]
    public void ConvertsInterfaceAndForeignImplementations(Type type)
    {
        Assert.True(new TableConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(Table))]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(IColumn))]
    [InlineData(typeof(IEnumerable<ITable>))]
    public void DoesNotConvertOwnRecordAndOtherTypes(Type type)
    {
        Assert.False(new TableConverter().CanConvert(type));
    }
}

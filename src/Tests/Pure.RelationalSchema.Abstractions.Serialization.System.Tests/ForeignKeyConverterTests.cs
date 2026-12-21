using System.Text.Json;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Abstractions.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using ForeignKey = RelationalSchema.ForeignKey.ForeignKey;

public sealed record ForeignKeyConverterTests
{
    private static FakeForeignKey Foreign()
    {
        ForeignKey foreignKey = Samples.ForeignKey();

        return new FakeForeignKey(
            foreignKey.ReferencingTable,
            foreignKey.ReferencingColumns,
            foreignKey.ReferencedTable,
            foreignKey.ReferencedColumns,
            new String("note")
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfaceAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize<IForeignKey>(
                Samples.ForeignKey(),
                Samples.Options(options)
            )
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize(Samples.ForeignKey(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize<object>(
                Samples.ForeignKey(),
                Samples.Options(options)
            )
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize(Foreign(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize<object>(Foreign(), Samples.Options(options))
        );
    }

    [Fact]
    public void WritesRuntimeTypesInCollections()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize<IForeignKey[]>(
            [Samples.ForeignKey(), Samples.ForeignKey()],
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new[] { Samples.ForeignKey(), Samples.ForeignKey() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new List<FakeForeignKey> { Foreign(), Foreign() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new object[] { Samples.ForeignKey(), Foreign() },
                options
            )
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<IForeignKey>(Samples.ForeignKey()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new Holder<ForeignKey>(Samples.ForeignKey()),
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeForeignKey>(Foreign()), options)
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
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<IForeignKey>(
                    Golden.Json("foreign-key", options),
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
            Golden.Json("foreign-key", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<ForeignKey>(
                    Golden.Json("foreign-key", options),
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
            JsonSerializer.Deserialize<FakeForeignKey>(
                Golden.Json("foreign-key", "default"),
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeForeignKey)}: read IForeignKey or ForeignKey.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(typeof(IForeignKey))]
    [InlineData(typeof(FakeForeignKey))]
    public void ConvertsInterfaceAndForeignImplementations(Type type)
    {
        Assert.True(new ForeignKeyConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(ForeignKey))]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(ITable))]
    [InlineData(typeof(IEnumerable<IForeignKey>))]
    public void DoesNotConvertOwnRecordAndOtherTypes(Type type)
    {
        Assert.False(new ForeignKeyConverter().CanConvert(type));
    }
}

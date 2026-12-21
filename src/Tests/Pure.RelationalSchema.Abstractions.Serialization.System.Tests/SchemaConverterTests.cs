using System.Text.Json;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Abstractions.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using Schema = RelationalSchema.Schema.Schema;

public sealed record SchemaConverterTests
{
    private static FakeSchema Foreign()
    {
        Schema schema = Samples.Schema();

        return new FakeSchema(
            schema.Name,
            schema.Tables,
            schema.ForeignKeys,
            new String("note")
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfaceAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("schema", options),
            JsonSerializer.Serialize<ISchema>(Samples.Schema(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("schema", options),
            JsonSerializer.Serialize(Samples.Schema(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("schema", options),
            JsonSerializer.Serialize<object>(Samples.Schema(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("schema", options),
            JsonSerializer.Serialize(Foreign(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("schema", options),
            JsonSerializer.Serialize<object>(Foreign(), Samples.Options(options))
        );
    }

    [Fact]
    public void WritesRuntimeTypesInCollections()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize<ISchema[]>(
            [Samples.Schema(), Samples.Schema()],
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new[] { Samples.Schema(), Samples.Schema() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new List<FakeSchema> { Foreign(), Foreign() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new object[] { Samples.Schema(), Foreign() },
                options
            )
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<ISchema>(Samples.Schema()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<Schema>(Samples.Schema()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeSchema>(Foreign()), options)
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
            Golden.Json("schema", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<ISchema>(
                    Golden.Json("schema", options),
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
            Golden.Json("schema", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<Schema>(
                    Golden.Json("schema", options),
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
            JsonSerializer.Deserialize<FakeSchema>(
                Golden.Json("schema", "default"),
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeSchema)}: read ISchema or Schema.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(typeof(ISchema))]
    [InlineData(typeof(FakeSchema))]
    public void ConvertsInterfaceAndForeignImplementations(Type type)
    {
        Assert.True(new SchemaConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(Schema))]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(ITable))]
    [InlineData(typeof(IEnumerable<ISchema>))]
    public void DoesNotConvertOwnRecordAndOtherTypes(Type type)
    {
        Assert.False(new SchemaConverter().CanConvert(type));
    }
}

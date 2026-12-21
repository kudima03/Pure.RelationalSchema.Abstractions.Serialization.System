using System.Text.Json;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;
using Pure.RelationalSchema.Abstractions.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

using Index = RelationalSchema.Index.Index;

public sealed record IndexConverterTests
{
    private static FakeIndex Foreign()
    {
        Index index = Samples.Index();

        return new FakeIndex(index.IsUnique, index.Columns, new String("note"));
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesInterfaceAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("index", options),
            JsonSerializer.Serialize<IIndex>(Samples.Index(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesRuntimeTypeAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("index", options),
            JsonSerializer.Serialize(Samples.Index(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("index", options),
            JsonSerializer.Serialize<object>(Samples.Index(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("index", options),
            JsonSerializer.Serialize(Foreign(), Samples.Options(options))
        );
    }

    [Theory]
    [InlineData("default")]
    [InlineData("web")]
    public void WritesForeignImplementationAsObjectAsReleased(string options)
    {
        Assert.Equal(
            Golden.Json("index", options),
            JsonSerializer.Serialize<object>(Foreign(), Samples.Options(options))
        );
    }

    [Fact]
    public void WritesRuntimeTypesInCollections()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize<IIndex[]>(
            [Samples.Index(), Samples.Index()],
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new[] { Samples.Index(), Samples.Index() }, options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(
                new List<FakeIndex> { Foreign(), Foreign() },
                options
            )
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new object[] { Samples.Index(), Foreign() }, options)
        );
    }

    [Fact]
    public void WritesRuntimeTypesInProperties()
    {
        JsonSerializerOptions options = Samples.DefaultOptions();
        string expected = JsonSerializer.Serialize(
            new Holder<IIndex>(Samples.Index()),
            options
        );

        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<Index>(Samples.Index()), options)
        );
        Assert.Equal(
            expected,
            JsonSerializer.Serialize(new Holder<FakeIndex>(Foreign()), options)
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
            Golden.Json("index", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<IIndex>(
                    Golden.Json("index", options),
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
            Golden.Json("index", options),
            JsonSerializer.Serialize(
                JsonSerializer.Deserialize<Index>(
                    Golden.Json("index", options),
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
            JsonSerializer.Deserialize<FakeIndex>(
                Golden.Json("index", "default"),
                Samples.DefaultOptions()
            )
        );

        Assert.StartsWith(
            $"Cannot read {typeof(FakeIndex)}: read IIndex or Index.",
            exception.Message
        );
    }

    [Theory]
    [InlineData(typeof(IIndex))]
    [InlineData(typeof(FakeIndex))]
    public void ConvertsInterfaceAndForeignImplementations(Type type)
    {
        Assert.True(new IndexConverter().CanConvert(type));
    }

    [Theory]
    [InlineData(typeof(Index))]
    [InlineData(typeof(object))]
    [InlineData(typeof(string))]
    [InlineData(typeof(ITable))]
    [InlineData(typeof(IEnumerable<IIndex>))]
    public void DoesNotConvertOwnRecordAndOtherTypes(Type type)
    {
        Assert.False(new IndexConverter().CanConvert(type));
    }
}

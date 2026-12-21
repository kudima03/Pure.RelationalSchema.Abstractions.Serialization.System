using System.Collections;
using System.Text.Json.Serialization;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests;

public sealed record RelationalSchemaConvertersTests
{
    [Fact]
    public void YieldsAllConverters()
    {
        Assert.Equal(
            [
                typeof(ColumnConverter),
                typeof(ColumnTypeConverter),
                typeof(ForeignKeyConverter),
                typeof(IndexConverter),
                typeof(SchemaConverter),
                typeof(TableConverter),
            ],
            new RelationalSchemaConverters().Select(x => x.GetType())
        );
    }

    [Fact]
    public void YieldsAllConvertersThroughNonGenericEnumerator()
    {
        IEnumerable converters = new RelationalSchemaConverters();

        Assert.Equal(6, converters.OfType<JsonConverter>().Count());
    }
}

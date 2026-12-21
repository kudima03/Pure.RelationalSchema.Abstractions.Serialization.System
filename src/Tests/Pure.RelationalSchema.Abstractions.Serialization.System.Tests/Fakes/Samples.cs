using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

using Column = RelationalSchema.Column.Column;
using ForeignKey = RelationalSchema.ForeignKey.ForeignKey;
using Index = RelationalSchema.Index.Index;
using Schema = RelationalSchema.Schema.Schema;
using Table = RelationalSchema.Table.Table;

internal static class Samples
{
    public static JsonSerializerOptions Options(string name)
    {
        return name == "web" ? WebOptions() : DefaultOptions();
    }

    public static JsonSerializerOptions DefaultOptions()
    {
        return WithConverters(new JsonSerializerOptions());
    }

    public static JsonSerializerOptions WebOptions()
    {
        return WithConverters(
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                WriteIndented = true,
                NewLine = "\n",
            }
        );
    }

    public static JsonSerializerOptions WithConverters(JsonSerializerOptions options)
    {
        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            options.Converters.Add(converter);
        }

        foreach (JsonConverter converter in new RelationalSchemaConverters())
        {
            options.Converters.Add(converter);
        }

        return options;
    }

    public static IReadOnlyList<IColumnType> ColumnTypes()
    {
        return
        [
            new BoolColumnType(),
            new DateColumnType(),
            new DateTimeColumnType(),
            new DeterminedHashColumnType(),
            new IntColumnType(),
            new LongColumnType(),
            new StringColumnType(),
            new TimeColumnType(),
            new UIntColumnType(),
            new ULongColumnType(),
            new UShortColumnType(),
            new DoubleColumnType(),
            new FloatColumnType(),
            new UuidColumnType(),
        ];
    }

    public static Column Column()
    {
        return new Column(new String("id"), new UuidColumnType());
    }

    public static Index Index()
    {
        return new Index(
            new True(),
            [Column(), new Column(new String("email"), new StringColumnType())]
        );
    }

    public static Table Table()
    {
        return new Table(
            new String("users"),
            [
                Column(),
                .. ColumnTypes()
                    .Select(x => new Column(new String($"{x.Name.TextValue}_value"), x))
                    .Cast<IColumn>(),
            ],
            [Index(), new Index(new False(), [Column()])]
        );
    }

    public static Table ReferencingTable()
    {
        return new Table(
            new String("orders"),
            [
                new Column(new String("number"), new LongColumnType()),
                new Column(new String("user_id"), new UuidColumnType()),
            ],
            [
                new Index(
                    new True(),
                    [new Column(new String("number"), new LongColumnType())]
                ),
            ]
        );
    }

    public static ForeignKey ForeignKey()
    {
        return new ForeignKey(
            ReferencingTable(),
            [new Column(new String("user_id"), new UuidColumnType())],
            Table(),
            [Column()]
        );
    }

    public static Schema Schema()
    {
        return new Schema(
            new String("shop"),
            [Table(), ReferencingTable()],
            [ForeignKey()]
        );
    }
}

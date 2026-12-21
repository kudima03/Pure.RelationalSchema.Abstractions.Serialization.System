using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Abstractions.Serialization.System;

using Table = RelationalSchema.Table.Table;

public sealed class TableConverter : JsonConverter<ITable>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(ITable).IsAssignableFrom(typeToConvert)
            && typeToConvert != typeof(Table);
    }

    public override ITable Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return typeToConvert != typeof(ITable)
            ? throw new NotSupportedException(
                $"Cannot read {typeToConvert}: read {nameof(ITable)} or {nameof(Table)}."
            )
            : (ITable)JsonSerializer.Deserialize<Table>(ref reader, options)!;
    }

    public override void Write(
        Utf8JsonWriter writer,
        ITable value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            new Table(value.Name, value.Columns, value.Indexes),
            options
        );
    }
}

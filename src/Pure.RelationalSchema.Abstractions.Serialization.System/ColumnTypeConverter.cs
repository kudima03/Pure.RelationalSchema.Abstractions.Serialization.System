using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.RelationalSchema.Abstractions.ColumnType;
using Pure.RelationalSchema.ColumnType;

namespace Pure.RelationalSchema.Abstractions.Serialization.System;

public sealed class ColumnTypeConverter : JsonConverter<IColumnType>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IColumnType).IsAssignableFrom(typeToConvert);
    }

    public override IColumnType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        IEnumerable<IColumnType> types =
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

        if (!types.Any(typeToConvert.IsInstanceOfType))
        {
            throw new NotSupportedException(
                $"Cannot read {typeToConvert}: read {nameof(IColumnType)} or one of its types."
            );
        }

        string columnType = JsonSerializer.Deserialize<string>(ref reader, options)!;

        return types.FirstOrDefault(x =>
            typeToConvert.IsInstanceOfType(x) && x.Name.TextValue == columnType
        ) ?? throw new JsonException($"Unable to deserialize {nameof(IColumnType)}");
    }

    public override void Write(
        Utf8JsonWriter writer,
        IColumnType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Name, options);
    }
}

using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeColumn : IColumn
{
    public FakeColumn(IString name, IColumnType type, IString note)
    {
        Name = name;
        Type = type;
        Note = note;
    }

    public IString Name { get; }

    public IColumnType Type { get; }

    public IString Note { get; }
}

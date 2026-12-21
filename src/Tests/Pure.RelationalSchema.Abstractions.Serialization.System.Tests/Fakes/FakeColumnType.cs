using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.ColumnType;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeColumnType : IColumnType
{
    public FakeColumnType(IString name, IString note)
    {
        Name = name;
        Note = note;
    }

    public IString Name { get; }

    public IString Note { get; }
}

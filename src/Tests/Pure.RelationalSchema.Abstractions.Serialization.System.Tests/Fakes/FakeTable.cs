using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeTable : ITable
{
    public FakeTable(
        IString name,
        IEnumerable<IColumn> columns,
        IEnumerable<IIndex> indexes,
        IString note
    )
    {
        Name = name;
        Columns = columns;
        Indexes = indexes;
        Note = note;
    }

    public IString Name { get; }

    public IEnumerable<IColumn> Columns { get; }

    public IEnumerable<IIndex> Indexes { get; }

    public IString Note { get; }
}

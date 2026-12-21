using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeForeignKey : IForeignKey
{
    public FakeForeignKey(
        ITable referencingTable,
        IEnumerable<IColumn> referencingColumns,
        ITable referencedTable,
        IEnumerable<IColumn> referencedColumns,
        IString note
    )
    {
        ReferencingTable = referencingTable;
        ReferencingColumns = referencingColumns;
        ReferencedTable = referencedTable;
        ReferencedColumns = referencedColumns;
        Note = note;
    }

    public ITable ReferencingTable { get; }

    public IEnumerable<IColumn> ReferencingColumns { get; }

    public ITable ReferencedTable { get; }

    public IEnumerable<IColumn> ReferencedColumns { get; }

    public IString Note { get; }
}

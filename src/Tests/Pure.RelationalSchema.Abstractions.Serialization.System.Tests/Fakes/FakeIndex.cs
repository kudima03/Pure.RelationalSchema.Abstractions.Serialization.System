using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeIndex : IIndex
{
    public FakeIndex(IBool isUnique, IEnumerable<IColumn> columns, IString note)
    {
        IsUnique = isUnique;
        Columns = columns;
        Note = note;
    }

    public IBool IsUnique { get; }

    public IEnumerable<IColumn> Columns { get; }

    public IString Note { get; }
}

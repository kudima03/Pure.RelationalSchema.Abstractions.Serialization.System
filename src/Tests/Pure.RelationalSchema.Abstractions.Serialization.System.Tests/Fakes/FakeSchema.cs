using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Abstractions.Serialization.System.Tests.Fakes;

internal sealed record FakeSchema : ISchema
{
    public FakeSchema(
        IString name,
        IEnumerable<ITable> tables,
        IEnumerable<IForeignKey> foreignKeys,
        IString note
    )
    {
        Name = name;
        Tables = tables;
        ForeignKeys = foreignKeys;
        Note = note;
    }

    public IString Name { get; }

    public IEnumerable<ITable> Tables { get; }

    public IEnumerable<IForeignKey> ForeignKeys { get; }

    public IString Note { get; }
}

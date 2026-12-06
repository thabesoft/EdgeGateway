namespace ThabeSoft.Difference.Entries;

public sealed record class CollectionDiffEntry : DiffEntry
{
    internal CollectionDiffEntry() { }

    public required CollectionDiffAction Action { get; init; }
}

public enum CollectionDiffAction
{
    Add,
    Remove,
}
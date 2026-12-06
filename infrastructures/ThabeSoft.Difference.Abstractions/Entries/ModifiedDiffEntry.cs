namespace ThabeSoft.Difference.Entries;


public sealed record class ModifiedDiffEntry<TValue> : DiffEntry
{
    internal ModifiedDiffEntry() { }

    public required TValue OldValue { get; init; }
    public required TValue NewValue { get; init; }
}
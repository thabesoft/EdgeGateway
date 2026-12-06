namespace ThabeSoft.Difference.Entries;

public sealed record class WrapDiffEntry : DiffEntry
{
    internal WrapDiffEntry() { }

    public required DiffEntry Content { get; init; }
}
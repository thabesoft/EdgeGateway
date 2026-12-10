namespace ThabeSoft.Difference.Entries;


public sealed record class ModifiedDiffEntry<TOwner, TValue> : DiffEntry<TOwner>
    where TOwner : notnull
    where TValue : notnull
{
    internal ModifiedDiffEntry() { }

    public required TValue OldValue { get; init; }
    public required TValue NewValue { get; init; }


    public override IDiffEntry WithAncestor(object parent)
    {
        return new ModifiedDiffEntry<TOwner, TValue>()
        {
            Owner = Owner,
            NewValue = NewValue,
            OldValue = OldValue,
            Ancestors = Ancestors.Add(parent)
        };
    }
}
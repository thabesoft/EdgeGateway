namespace ThabeSoft.Difference.Entries;


public abstract record class DiffEntry
{
    internal DiffEntry() { }

    public required object Owner { get; init; }


    public static ModifiedDiffEntry<TValue> Modified<TValue>(object owner, TValue old, TValue @new)
    {
        return new()
        {
            Owner = owner,
            OldValue = old,
            NewValue = @new
        };
    }

    public static CollectionDiffEntry Add(object owner)
    {
        return new()
        {
            Owner = owner,
            Action = CollectionDiffAction.Add
        };
    }
    public static CollectionDiffEntry Remove(object owner)
    {
        return new()
        {
            Owner = owner,
            Action = CollectionDiffAction.Remove
        };
    }
}
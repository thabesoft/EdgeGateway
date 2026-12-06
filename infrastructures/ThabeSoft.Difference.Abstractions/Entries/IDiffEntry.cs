using System.Collections.Immutable;

namespace ThabeSoft.Difference.Entries;

public interface IDiffEntry
{
    ImmutableArray<object> Ancestors { get; }
    IDiffEntry WithAncestor(object ancestor);
}


public static class DiffEntry
{
    extension(IDiffEntry entry)
    {
        public T FindAncestor<T>()
            where T : notnull
        {
            foreach(var ancestor in entry.Ancestors)
            {
                if (ancestor is T owner)
                    return owner;
            }

            throw new InvalidOperationException("未查询到");
        }
    }

    public static ModifiedDiffEntry<TOwner, TValue> Modified<TOwner, TValue>(TOwner owner, TValue old, TValue @new)
        where TOwner : notnull
        where TValue : notnull
    {
        return new()
        {
            Owner = owner,
            OldValue = old,
            NewValue = @new
        };
    }

    public static CollectionAddDiffEntry<TOwner> Add<TOwner>(TOwner owner)
        where TOwner : notnull
    {
        return new()
        {
            Owner = owner
        };
    }
    public static CollectionRemoveDiffEntry<TOwner> Remove<TOwner>(TOwner owner)
        where TOwner : notnull
    {
        return new()
        {
            Owner = owner
        };
    }
}

public abstract record class DiffEntry<TOwner> : IDiffEntry
    where TOwner : notnull
{
    internal DiffEntry() { }

    public required TOwner Owner { get; init; }
    public ImmutableArray<object> Ancestors { get; init; } = [];

    public abstract IDiffEntry WithAncestor(object ancestor);
}
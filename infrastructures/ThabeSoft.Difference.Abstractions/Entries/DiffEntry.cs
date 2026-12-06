namespace ThabeSoft.Difference.Entries;


public abstract record class DiffEntry
{
    internal DiffEntry() { }

    public required object Owner { get; init; }


    public static ModifiedDiffEntry Modified(object owner, object old, object @new)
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

    public static WrapDiffEntry Wrap(object owner, DiffEntry content)
    {
        return new()
        {
            Owner = owner,
            Content = content
        };
    }
}

public static class DiffEntryExtensions
{
    extension(DiffEntry entry)
    {
        public IEnumerable<DiffEntry> Flatten()
        {
            if (entry is WrapDiffEntry wrapper)
            {
                foreach (var child in wrapper.Content.Flatten())
                {
                    yield return child;
                }
            }
            else
            {
                yield return entry;
            }
        }
    }
}
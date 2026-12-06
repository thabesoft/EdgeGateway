namespace ThabeSoft.Difference.Entries;

public sealed record class CollectionRemoveDiffEntry<TOwner> : DiffEntry<TOwner>
    where TOwner : notnull
{
    internal CollectionRemoveDiffEntry() { }

    public override IDiffEntry WithAncestor(object parent)
    {
        return new CollectionRemoveDiffEntry<TOwner>()
        {
            Owner = Owner,
            Ancestors = Ancestors.Add(parent)
        };
    }
}
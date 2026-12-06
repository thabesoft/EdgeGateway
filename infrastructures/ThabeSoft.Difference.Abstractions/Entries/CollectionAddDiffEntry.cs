namespace ThabeSoft.Difference.Entries;


public sealed record class CollectionAddDiffEntry<TOwner> : DiffEntry<TOwner>
    where TOwner : notnull
{
    internal CollectionAddDiffEntry() { }

    public override IDiffEntry WithAncestor(object parent)
    {
        return new CollectionAddDiffEntry<TOwner>()
        {
            Owner = Owner,
            Ancestors = Ancestors.Add(parent)
        };
    }
}

using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;

namespace ThabeSoft.Protocols;


public abstract record ProtocolDescriptor : IEquatable<ProtocolDescriptor>, IDifferenceable<ProtocolDescriptor>
{
    public abstract ProtocolType Type { get; }

    public virtual IEnumerable<IDiffEntry> Difference(ProtocolDescriptor newValue)
    {
        if (Type != newValue.Type)
            yield return DiffEntry.Modified(this, Type, newValue.Type);
    }
}
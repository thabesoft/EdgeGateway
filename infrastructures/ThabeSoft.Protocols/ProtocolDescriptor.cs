namespace ThabeSoft.Protocols;


public abstract record ProtocolDescriptor : IEquatable<ProtocolDescriptor>
{
    public abstract ProtocolType Type { get; }
}
using ThabeSoft.Primitives.Guard;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class SubscriptionOptions : IDifferenceable<SubscriptionOptions>
{
    public required string Name { get; set; }
    public required ISubscriptionDescriptor Descriptor { get; set => field = value.Required(); }


    public IEnumerable<IDiffEntry> Difference(SubscriptionOptions other)
    {
        return Descriptor.Difference(other.Descriptor);
    }
}
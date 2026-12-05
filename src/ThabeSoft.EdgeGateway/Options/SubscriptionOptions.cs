using ThabeSoft.Primitives.Guard;
using ThabeSoft.EdgeGateway.Subscription;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class SubscriptionOptions
{
    public required ISubscriptionDescriptor Descriptor { get; set => field = value.Required(); }
}
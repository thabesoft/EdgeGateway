using System.Collections.Immutable;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class DeviceOptions
{
    public required DeviceDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<SubscriptionOptions> Subscriptions { get; set => field = [.. value.WhereNotNull()]; } = [];
}

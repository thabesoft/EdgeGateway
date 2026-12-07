using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class DeviceOptions : IDifferenceable<DeviceOptions>
{
    public required string Name { get; set; }
    public required DeviceDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<SubscriptionOptions> Subscriptions { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<IDiffEntry> Difference(DeviceOptions newValue)
    {
        foreach (var i in Descriptor.Difference(newValue.Descriptor).Parent(this))
            yield return i;

        foreach (var i in Subscriptions.Difference(newValue.Subscriptions, x => x.Descriptor.Id).Parent(this))
            yield return i;
    }
}

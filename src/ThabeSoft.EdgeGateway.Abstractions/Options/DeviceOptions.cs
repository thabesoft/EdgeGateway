using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class DeviceOptions : IDifferenceable<DeviceOptions>
{
    public required DeviceDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<SubscriptionOptions> Subscriptions { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<DiffEntry> Difference(DeviceOptions newValue)
    {
        foreach (var i in Descriptor.Difference(newValue.Descriptor))
            yield return DiffEntry.Wrap(this, i);

        foreach (var i in Subscriptions.Difference(newValue.Subscriptions, x => x.Descriptor.Id))
            yield return DiffEntry.Wrap(this, i);
    }
}

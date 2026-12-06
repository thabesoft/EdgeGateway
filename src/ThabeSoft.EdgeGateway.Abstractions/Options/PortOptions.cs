using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class PortOptions : IDifferenceable<PortOptions>
{
    public required PortDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<DeviceOptions> Devices { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<DiffEntry> Difference(PortOptions newValue)
    {
        foreach (var i in Descriptor.Difference(newValue.Descriptor))
            yield return DiffEntry.Wrap(this, i);

        foreach (var i in Devices.Difference(newValue.Devices, x => x.Descriptor.Id))
            yield return DiffEntry.Wrap(this, i);
    }
}

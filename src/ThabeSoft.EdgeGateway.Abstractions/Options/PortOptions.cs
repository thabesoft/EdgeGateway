using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class PortOptions : IDifferenceable<PortOptions>
{
    public required string Name { get; set; }
    public required PortDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<DeviceOptions> Devices { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<IDiffEntry> Difference(PortOptions newValue)
    {
        foreach (var i in Descriptor.Difference(newValue.Descriptor).Parent(this))
            yield return i;

        foreach (var i in Devices.Difference(newValue.Devices, x => x.Descriptor.Id).Parent(this))
            yield return i;
    }
}

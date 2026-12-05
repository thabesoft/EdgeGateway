using System.Collections.Immutable;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class PortOptions
{
    public required PortDescriptor Descriptor { get; set => field = value.Required(); }
    public ImmutableArray<DeviceOptions> Devices { get; set => field = [.. value.WhereNotNull()]; } = [];
}

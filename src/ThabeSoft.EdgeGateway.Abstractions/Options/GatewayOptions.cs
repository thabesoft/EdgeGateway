using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.Guard;

namespace ThabeSoft.EdgeGateway.Options;


public sealed record class GatewayOptions : IDifferenceable<GatewayOptions>
{
    public const string SelectionPath = "Gateway";


    public GatewayDescriptor Descriptor { get; set => field = value.Required(); } = GatewayDescriptor.Default;
    public ImmutableArray<PortOptions> Ports { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<IDiffEntry> Difference(GatewayOptions newValue)
    {
        foreach (var i in Ports.Difference(newValue.Ports, key => key.Descriptor.Id).Parent(this))
            yield return i;
    }
}

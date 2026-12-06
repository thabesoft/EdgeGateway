using System.Collections.Immutable;
using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Configuration;


public sealed record class GatewayOptions : IDifferenceable<GatewayOptions>
{
    public const string SelectionPath = "Gateway";

    public ImmutableArray<PortOptions> Ports { get; set => field = [.. value.WhereNotNull()]; } = [];


    public IEnumerable<DiffEntry> Difference(GatewayOptions newValue)
    {
        foreach (var i in Ports.Difference(newValue.Ports, key => key.Descriptor.Id))
            yield return DiffEntry.Wrap(this, i);
    }
}

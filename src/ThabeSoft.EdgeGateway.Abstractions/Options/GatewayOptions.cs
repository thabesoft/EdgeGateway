using System.Collections.Immutable;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.EdgeGateway.Configuration;


public sealed record class GatewayOptions
{
    public const string SelectionPath = "Gateway";

    public ImmutableArray<PortOptions> Ports { get; set => field = [.. value.WhereNotNull()]; } = [];
}

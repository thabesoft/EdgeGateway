using Microsoft.Extensions.Logging;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Transports;

namespace ThabeSoft.EdgeGateway.Options;


internal sealed class GatewayOptionsMigrator(IGateway gateway, ILogger<GatewayOptionsMigrator> logger)
{
    private readonly static GatewayOptions _emptyGatewayOptions = new();

    public async Task MigrationAsync(GatewayOptions? old, GatewayOptions @new, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(@new);

        foreach (var diff in (old ?? _emptyGatewayOptions).Difference(@new))
        {
            await Fuck(diff, cancellationToken: cancellationToken);
        }
    }

    private async Task Fuck(IDiffEntry entry, CancellationToken cancellationToken = default)
    {
        switch(entry)
        {
            case ModifiedDiffEntry<GatewayOptions, PortOptions> modified:
                logger.LogInformation("1");
                break;

            // Ports
            case CollectionAddDiffEntry<PortOptions> add:
                await gateway.AddPortAsync(add.Owner, cancellationToken);
                break;
            case CollectionRemoveDiffEntry<PortOptions> remove:
                await gateway.RemovePortAsync(remove.Owner.Descriptor.Id, cancellationToken);
                break;
            case ModifiedDiffEntry<PortOptions, PortDescriptor> modified:
                await gateway.RemovePortAsync(modified.OldValue.Id, cancellationToken);
                await gateway.AddPortAsync(modified.NewValue, cancellationToken);
                break;
            case ModifiedDiffEntry<TransportDescriptor, ConnectionEndpoint> modified:
                var options = modified.FindAncestor<PortOptions>();
                await gateway.RemovePortAsync(options.Descriptor.Id, cancellationToken);
                await gateway.AddPortAsync(options, cancellationToken);
                break;
        }
    }
}
using Microsoft.Extensions.Logging;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Transports;

namespace ThabeSoft.EdgeGateway.Hosting.HostedServices;


internal sealed class GatewayOptionsMigrator(IGateway gateway, ILogger<GatewayOptionsMigrator> logger)
{
    private readonly static GatewayOptions _emptyGatewayOptions = new();

    public async Task MigrationAsync(GatewayOptions? old, GatewayOptions @new, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(@new);

        foreach (var diff in (old ?? _emptyGatewayOptions).Difference(@new))
        {
            await HandleAsync(diff, cancellationToken: cancellationToken);
        }
    }

    private async Task HandleAsync(IDiffEntry entry, CancellationToken cancellationToken = default)
    {
        switch(entry)
        {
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
                if(options is null)
                {
                    logger.LogError("严重错误：无法在 Diff 上下文中找到 Transport 所属的 PortOptions！已跳过该端口的重建。");
                    break;
                }
                await gateway.RemovePortAsync(options.Descriptor.Id, cancellationToken);
                await gateway.AddPortAsync(options, cancellationToken);
                break;

            // Devices
            case CollectionAddDiffEntry<DeviceOptions> add:
                var portOptions = add.FindAncestor<PortOptions>();
                if(portOptions is null)
                {
                    logger.LogError("严重错误：无法在 Diff 上下文中找到 Transport 所属的 PortOptions！已跳过该端口的重建。");
                    break;
                }
                if(!gateway.Ports.TryGetValue(portOptions.Descriptor.Id, out var port))
                {
                    logger.LogError("严重错误：无法在 Diff 上下文中找到 Transport 所属的 PortOptions！已跳过该端口的重建。");
                    break;
                }
                await port.AddDeviceAsync(add.Owner, cancellationToken);
                break;
        }
    }
}
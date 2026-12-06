using Microsoft.Extensions.Logging;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Transports;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.Options;


internal sealed class GatewayOptionsMigrator(IGateway gateway, ILogger<GatewayOptionsMigrator> logger)
{
    private readonly static GatewayOptions EmptyGatewayOptions = new();

    public async Task MigrationAsync(GatewayOptions? old, GatewayOptions @new, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(@new);

        foreach (var diff in (old ?? EmptyGatewayOptions).Difference(@new))
        {
            if (diff is CollectionDiffEntry collection)
            {
                logger.LogInformation(collection.ToString());

            }
            if (diff is WrapDiffEntry wrap)
            {
                logger.LogInformation(wrap.ToString());
            }

            if (diff is ModifiedDiffEntry modified)
            {
                logger.LogInformation(modified.ToString());
            }
        }
    }
}
using Microsoft.Extensions.Logging;
using ThabeSoft.EdgeGateway.Configuration;

namespace ThabeSoft.EdgeGateway.Options.Diff;


internal sealed class GatewayOptionsMigrator(IGateway gateway, ILogger<GatewayOptionsMigrator> logger)
{
    public async Task MigrationAsync(GatewayOptions? old, GatewayOptions @new, CancellationToken cancellationToken)
    {
        if (old is not null)
        {
            var oldPorts = old.Ports.ToDictionary(p => p.Descriptor.Id);
            var newPorts = @new.Ports.ToDictionary(p => p.Descriptor.Id);


            // 删除：旧的有，新的没有
            foreach (var (id, _) in oldPorts)
            {
                if (!newPorts.ContainsKey(id))
                {
                    try { await gateway.RemovePortAsync(id, cancellationToken); }
                    catch (Exception ex) { logger.LogError(ex, "移除端口 {Id} 失败", id); }
                }
            }

            // 新增：新的有，旧的没有
            foreach (var (id, portCfg) in newPorts)
            {
                if (!oldPorts.ContainsKey(id))
                {
                    try { await AddPortRecursiveAsync(portCfg, cancellationToken); }
                    catch (Exception ex) { logger.LogError(ex, "新增端口 {Id} 失败", id); }
                }
            }

            // 修改：两边都有，但内容不同
            foreach (var (id, newPortCfg) in newPorts)
            {
                if (oldPorts.TryGetValue(id, out var oldPortCfg) && oldPortCfg != newPortCfg)
                {
                    try
                    {
                        await gateway.RemovePortAsync(id, cancellationToken);
                        await AddPortRecursiveAsync(newPortCfg, cancellationToken);
                    }
                    catch (Exception ex) { logger.LogError(ex, "重建端口 {Id} 失败", id); }
                }
            }
        }
    }

    private async Task AddPortRecursiveAsync(PortOptions portConfig, CancellationToken cancellationToken)
    {
        var port = await gateway.AddPortAsync(portConfig.Descriptor, cancellationToken);

        foreach (var deviceConfig in portConfig.Devices)
        {
            var device = await port.AddDeviceAsync(deviceConfig.Descriptor, cancellationToken);

            foreach (var subscriptionsConfig in deviceConfig.Subscriptions)
            {
                var descriptor = subscriptionsConfig.Descriptor;
                await descriptor.AddToDeviceAsync(device, cancellationToken);
            }
        }
    }
}
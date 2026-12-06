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
            if(diff is CollectionDiffEntry collectionDiff)
            {

            }


            switch (diff)
            {
                case CollectionDiffEntry { Action: CollectionDiffAction.Add } addEntry:
                    await HandleAddAsync(addEntry, cancellationToken);
                    break;

                case CollectionDiffEntry { Action: CollectionDiffAction.Remove } removeEntry:
                    await HandleRemoveAsync(removeEntry, cancellationToken);
                    break;

                case ModifiedDiffEntry<TransportDescriptor> transportDiff:
                    await HandleTransportChangeAsync(transportDiff, @new, cancellationToken);
                    break;

                case ModifiedDiffEntry<TriggerDescriptor> triggerDiff:
                    await HandleTriggerChangeAsync(triggerDiff, cancellationToken);
                    break;

                default:
                    logger.LogWarning("未知的差异类型: {Diff}", diff);
                    break;
            }
        }
    }

    private async Task HandleAddAsync(CollectionDiffEntry diff, CancellationToken cancellationToken)
    {

    }

    private async Task HandleRemoveAsync(CollectionDiffEntry diff, CancellationToken cancellationToken)
    {

    }


    private async Task HandleTransportChangeAsync(ModifiedDiffEntry<TransportDescriptor> diff, GatewayOptions newOptions, CancellationToken cancellationToken)
    {
        // diff.Owner 应该能告诉你这是哪个 Port（假设你把它改成了 PortId）
        var portId = (PortId)diff.Owner;
        logger.LogInformation("端口 {PortId} 的传输方式发生变化: {Old} -> {New}", portId, diff.OldValue, diff.NewValue);

        // ⭐ 核心逻辑：物理连接参数变了，必须重建 Port
        // 1. 从 Gateway 中移除旧的 Port
        await gateway.RemovePortAsync(portId, cancellationToken);

        // 2. 从新的配置树里找到这个 Port 的新配置
        var newPortOptions = newOptions.Ports.First(p => p.Descriptor.Id == portId);

        // 3. 重新添加（AddPortAsync 内部会自动根据新的 TransportDescriptor 去连 TCP 或串口）
        await gateway.AddPortAsync(newPortOptions.Descriptor, cancellationToken);

        logger.LogInformation("端口 {PortId} 传输方式更新完成，已重建连接。", portId);
    }

    private async Task HandleTriggerChangeAsync(ModifiedDiffEntry<TriggerDescriptor> diff, CancellationToken ct)
    {
        var subId = (SubscriptionId)diff.Owner;
        logger.LogInformation("订阅 {SubId} 的触发器发生变更: {Old} -> {New}", subId, diff.OldValue, diff.NewValue);

        // 这里不需要销毁设备，只需要在内存里更新订阅的 Trigger
        // 假设你的 gateway 有接口可以精准更新 Trigger
        // await gateway.UpdateSubscriptionTriggerAsync(subId, diff.NewValue, ct); 
    }
}
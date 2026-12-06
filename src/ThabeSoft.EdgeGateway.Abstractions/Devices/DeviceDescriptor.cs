using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.Collections;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives.Guard;
using ThabeSoft.Protocols;

namespace ThabeSoft.EdgeGateway.Devices;


public sealed record class DeviceDescriptor : IDifferenceable<DeviceDescriptor>
{
    public DeviceId Id { get; init => field = value.Required(); } = DeviceId.Create();
    public required ProtocolDescriptor Protocol { get; init => field = value.Required(); }
    public LifecycleStateMachineDescriptor StateMachine { get; init => field = value.Required(); } = Lifecycle.RetryableStateMachine();
    public LifecycleBatchExecutorDescriptor SubscriptionBatchExecutor { get; init; } = Lifecycle.BatchExecutor();


    public IEnumerable<IDiffEntry> Difference(DeviceDescriptor newValue)
    {
        if (Id != newValue.Id)
            yield break;

        foreach (var i in Protocol.Difference(newValue.Protocol).Parent(this))
            yield return i;

        // TODO: 状态机对比
    }
}
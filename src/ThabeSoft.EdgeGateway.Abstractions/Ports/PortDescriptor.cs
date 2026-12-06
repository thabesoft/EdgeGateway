using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.Collections;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives.Guard;
using ThabeSoft.Transports;

namespace ThabeSoft.EdgeGateway.Ports;


public sealed record class PortDescriptor : IDifferenceable<PortDescriptor>
{
    public PortId Id { get; init => field = value.Required(); } = PortId.Create();
    public required TransportDescriptor Transport { get; init => field = value.Required(); }


    public LifecycleStateMachineDescriptor StateMachine { get; init => field = value.Required(); } = Lifecycle.RetryableStateMachine(x => x
        .WithStartTimeout(TimeSpan.FromSeconds(30))
        .WithStopTimeout(TimeSpan.FromSeconds(15))
        .WithDisposeTimeout(TimeSpan.FromSeconds(10))
        .WithExecuteTimeout(TimeSpan.FromSeconds(5))
    );
    public LifecycleBatchExecutorDescriptor DeviceBatchExecutor { get; init => field = value.Required(); } = Lifecycle.BatchExecutor(x => x
        .WithItemStartTimeout(TimeSpan.FromSeconds(5))
        .WithItemStopTimeout(TimeSpan.FromSeconds(5))
        .WithItemDisposeTimeout(TimeSpan.FromSeconds(5))
        .WithMaxConcurrency(3)
    );


    public IEnumerable<DiffEntry> Difference(PortDescriptor newValue)
    {
        if (Id != newValue.Id)
            yield return DiffEntry.Modified(this, Id, newValue.Id);

        foreach (var i in Transport.Difference(newValue.Transport))
            yield return i;

        // TODO: 状态机差异对比没写
    }
}
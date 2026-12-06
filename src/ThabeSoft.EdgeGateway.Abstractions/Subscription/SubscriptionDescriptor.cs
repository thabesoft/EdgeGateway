using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives.Guard;
using ThabeSoft.Protocols.Accessor;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.Subscription;


/// <summary>
/// 订阅描述
/// </summary>
public interface ISubscriptionDescriptor : IDifferenceable<ISubscriptionDescriptor>, IEquatable<ISubscriptionDescriptor>
{
    SubscriptionId Id { get; }
    TriggerDescriptor Trigger { get; }
    IDataAccessDescriptor Tag { get; }
    LifecycleStateMachineDescriptor StateMachine { get; }

    ValueTask<ISubscription> AddToDeviceAsync(IDevice device, CancellationToken cancellationToken = default);
}


/// <summary>
/// 订阅描述
/// </summary>
public sealed record class SubscriptionDescriptor<T> : ISubscriptionDescriptor
    where T : notnull
{
    public SubscriptionId Id { get; init => field = value.Required(); } = SubscriptionId.Create();
    public required DataAccessDescriptor<T> Tag { get; init => field = value.Required(); }
    public required TriggerDescriptor Trigger { get; init => field = value.Required(); }
    public LifecycleStateMachineDescriptor StateMachine { get; init => field = value.Required(); } = Lifecycle.StrictStateMachine();

    IDataAccessDescriptor ISubscriptionDescriptor.Tag => Tag;


    public ValueTask<ISubscription<T>> AddToDeviceAsync(IDevice device, CancellationToken cancellationToken = default) =>
        device.AddSubscriptionAsync(this, cancellationToken);
    async ValueTask<ISubscription> ISubscriptionDescriptor.AddToDeviceAsync(IDevice device, CancellationToken cancellationToken) =>
       await AddToDeviceAsync(device, cancellationToken);


    public bool Equals(ISubscriptionDescriptor other)
    {
        return other is SubscriptionDescriptor<T> subscription && subscription.Equals(this);
    }

    public IEnumerable<DiffEntry> Difference(ISubscriptionDescriptor newValue)
    {
        if (!Id.Equals(newValue.Id))
            throw new InvalidOperationException("无法对比不同 ID 的订阅实例");

        return GetDifferences();

        IEnumerable<DiffEntry> GetDifferences()
        {
            if (!Tag.Equals(newValue.Tag))
                yield return DiffEntry.Modified(this, Tag, newValue.Tag);

            if (!Trigger.Equals(newValue.Trigger))
                yield return DiffEntry.Modified(this, Trigger, newValue.Trigger);

            if (!StateMachine.Equals(newValue.StateMachine))
                yield return DiffEntry.Modified(this, StateMachine, newValue.StateMachine);
        }
    }
}

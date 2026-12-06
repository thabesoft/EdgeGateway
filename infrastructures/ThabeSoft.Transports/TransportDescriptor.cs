using ThabeSoft.Difference;
using ThabeSoft.Difference.Entries;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Transports;


public abstract record class TransportDescriptor : IDifferenceable<TransportDescriptor>
{
    public abstract ConnectionEndpoint Endpoint { get; }
    public RetryDescriptor Retry { get; init => field = value.Required(); } = Transports.Retry.Default;
    public LifecycleStateMachineDescriptor StateMachine { get; init => field = value.Required(); } = Lifecycle.StrictStateMachine();


    public IEnumerable<IDiffEntry> Difference(TransportDescriptor newValue)
    {
        if (Endpoint != newValue.Endpoint)
            yield return DiffEntry.Modified(this, Endpoint, newValue.Endpoint);

        if (Retry != newValue.Retry)
            yield return DiffEntry.Modified(this, Retry, newValue.Retry);

        if (StateMachine != newValue.StateMachine)
            yield return DiffEntry.Modified(this, StateMachine, newValue.StateMachine);
    }
}
using ThabeSoft.Protocols.Accessor;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.Subscription;


public static class Subscription
{
    public static SubscriptionDescriptor<T> Create<T>(SubscriptionId id, DataAccessDescriptor<T> tag, TriggerDescriptor trigger) where T : notnull
    {
        return new() { Id = id, Tag = tag, Trigger = trigger };
    }

    public static SubscriptionDescriptor<T> Create<T>(DataAccessDescriptor<T> tag, TriggerDescriptor trigger) where T : notnull
    {
        return Create(SubscriptionId.Create(), tag, trigger);
    }
}
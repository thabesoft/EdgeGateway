using Microsoft.Extensions.Configuration;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Triggers.Interval;


internal sealed class IntervalTriggerDescriptorConfigMapper : IConfigurationMapper<TriggerDescriptor>
{
    public bool CanMap(IConfiguration root)
    {
        if (!Enum.TryParse<TriggerType>(root.GetSection("Type").Value, true, out var enumValue))
            return false;

        return enumValue == TriggerType.Interval;
    }

    public TriggerDescriptor Map(IConfiguration root)
    {
        var timespan = root.GetSection("Interval").Value
            .Required("缺少间隔时间")
            .ToTimeSpan();

        return Trigger.Interval(timespan);
    }
}
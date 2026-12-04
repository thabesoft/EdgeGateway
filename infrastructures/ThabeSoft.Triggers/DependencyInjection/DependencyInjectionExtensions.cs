using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Triggers.Interval;
using ThabeSoft.Triggers.Signal;

namespace ThabeSoft.Triggers.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加触发器模块
        /// </summary>
        public IServiceCollection AddTriggers()
        {
            descriptors.AddTriggerScheduling();
            descriptors.AddIntervalTrigger();
            descriptors.AddSignalTrigger();

            return descriptors;
        }

        /// <summary>
        /// 添加触发器调度能力
        /// </summary>
        public IServiceCollection AddTriggerScheduling()
        {
            descriptors.TryAddSingleton<ITriggerScheduler, TriggerScheduler>();
            descriptors.TryAddSingleton<ITriggerFactory, TriggerFactory>();
            return descriptors;
        }

        /// <summary>
        /// 添加间隔触发器能力
        /// </summary>
        public IServiceCollection AddIntervalTrigger()
        {
            descriptors.TryAddSingleton(TimeProvider.System);
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ITriggerResolver, IntervalTriggerResolver>());

            // Config
            descriptors.AddTriggerConfigMapper<IntervalTriggerDescriptorConfigMapper>();
            return descriptors;
        }

        /// <summary>
        /// 添加信号触发器能力
        /// </summary>
        public IServiceCollection AddSignalTrigger()
        {
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ITriggerResolver, SignalTriggerResolver>());
            return descriptors;
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Lifecycles.BackgroundTask;
using ThabeSoft.Lifecycles.Collections;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Lifecycles.StateMachines.Retryable;
using ThabeSoft.Lifecycles.StateMachines.Strict;

namespace ThabeSoft.Lifecycles.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加生命周期模块
        /// </summary>
        public IServiceCollection AddLifecycles()
        {
            // 状态机
            descriptors.TryAddSingleton<ILifecycleStateMachineFactory, LifecycleStateMachineFactory>();
            descriptors.TryAddSingleton<ILifecycleStateMachineResolver, StrictLifecycleStateMachineFactory>();
            descriptors.TryAddSingleton<ILifecycleStateMachineResolver, RetryableLifecycleStateMachineResolver>();
            descriptors.TryAddSingleton<IConfigurationMapper<LifecycleStateMachineDescriptor>, LifecycleStateMachineConfigurationMapper>();

            // 集合
            descriptors.TryAddSingleton<ILifecycleKeyedCollectionFactory, LifecycleKeyedCollectionFactory>();
            descriptors.TryAddSingleton<ILifecycleBatchExecutorFactory, LifecycleBatchExecutorFactory>();


            // 生命周期
            descriptors.TryAddSingleton<ILifecycleFactory, LifecycleFactory>();
            descriptors.TryAddSingleton<ILifecycleResolver, BakgroundTaskLifecycleResolver>();


            return descriptors;
        }
    }
}
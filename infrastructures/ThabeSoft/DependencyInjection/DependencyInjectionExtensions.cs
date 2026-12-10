using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.EdgeGateway.Events;
using ThabeSoft.Primitives;

namespace ThabeSoft.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 提供自定义依赖业务创建能力
        /// </summary>
        public IServiceCollection AddServiceFactory()
        {
            descriptors.TryAddSingleton<IServiceFactory, ServiceFactory>();
            return descriptors;
        }

        /// <summary>
        /// 提供事件发布订阅能力
        /// </summary>
        public IServiceCollection AddEventBus()
        {
            // 事件总线
            descriptors.TryAddSingleton<EventBus>();
            descriptors.TryAddSingleton<IEventPublisher>(sp => sp.GetRequiredService<EventBus>());
            descriptors.TryAddSingleton<IEventSubscriber>(sp => sp.GetRequiredService<EventBus>());

            return descriptors;
        }
    }
}
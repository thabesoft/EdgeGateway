using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Configuration.Diff;
using ThabeSoft.EdgeGateway.Configuration.Mappers;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Events;
using ThabeSoft.EdgeGateway.Hosting;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Readings;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Transports;

namespace ThabeSoft.EdgeGateway.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加网关业务: Event, Readings, Subscriptions, Devices, Ports, Gateway, Config
        /// </summary>
        public IServiceCollection AddEdgeGateway(GatewayDescriptor? gatewayDescriptor = null)
        {
            // 配置解析
            descriptors.TryAddSingleton<GatewayConfigApplier>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigMapper<GatewayConfig>, GatewayConfigMapper>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigMapper<RetryDescriptor>, RetryDescriptorConfigMapper>());
            // 事件总线
            descriptors.TryAddSingleton<EventBus>();
            descriptors.TryAddSingleton<IEventPublisher>(sp => sp.GetRequiredService<EventBus>());
            descriptors.TryAddSingleton<IEventSubscriber>(sp => sp.GetRequiredService<EventBus>());



            // 数据点读取
            descriptors.TryAddSingleton<ReadingSinkBus>();
            descriptors.TryAddSingleton<IReadingSink, TestReadingSink>();

            // 订阅管理
            descriptors.TryAddSingleton<SubscriptionFactory>();
            descriptors.TryAddSingleton<SubscriptionManagerFactory>();

            // 设备管理
            descriptors.TryAddSingleton<DeviceFactory>();
            descriptors.TryAddSingleton<DeviceManagerFactory>();

            // 端口管理
            descriptors.TryAddSingleton<PortFactory>();
            descriptors.TryAddSingleton<PortManagerFactory>();

            // 网关管理
            descriptors.TryAddSingleton<GatewayFactory>();
            descriptors.TryAddSingleton<IGateway>(sp =>
            {
                var gatewayFactory = sp.GetRequiredService<GatewayFactory>();
                return gatewayFactory.Create(gatewayDescriptor ?? new());
            });

            return descriptors;
        }

        /// <summary>
        /// 提供网关跟随Host启动能力
        /// </summary>
        public IServiceCollection AddEdgeGatewayHost()
        {
            return descriptors.AddHostedService<LaunchHostedService>();
        }
    }
}
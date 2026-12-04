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
            descriptors.AddEdgeGatewayEvents();
            descriptors.AddEdgeGatewayReadings();
            descriptors.AddEdgeGatewaySubscriptions();
            descriptors.AddEdgeGatewayDevices();
            descriptors.AddEdgeGatewayPorts();
            descriptors.AddEdgeGatewayCore(gatewayDescriptor ?? new());

            descriptors.AddEdgeGatewayConfig();
            return descriptors;
        }

        /// <summary>
        /// 提供网关跟随Host启动能力
        /// </summary>
        public IServiceCollection AddEdgeGatewayHost()
        {
            return descriptors.AddHostedService<LaunchHostedService>();
        }


        /// <summary>
        /// 提供网关配置解析映射能力
        /// </summary>
        internal void AddEdgeGatewayConfig()
        {
            descriptors.TryAddSingleton<GatewayConfigApplier>();
            // Gateway
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigMapper<GatewayConfig>, GatewayConfigMapper>());
            // Retry
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigMapper<RetryDescriptor>, RetryDescriptorConfigMapper>());
        }

        /// <summary>
        /// 提供网关和网关工厂
        /// </summary>
        internal void AddEdgeGatewayCore(GatewayDescriptor descriptor)
        {
            descriptors.TryAddSingleton<GatewayFactory>();
            descriptors.TryAddSingleton<IGateway>(sp =>
            {
                var gatewayFactory = sp.GetRequiredService<GatewayFactory>();
                return gatewayFactory.Create(descriptor);
            });
        }
        /// <summary>
        /// 提供网关端口管理能力
        /// </summary>
        internal void AddEdgeGatewayPorts()
        {
            descriptors.TryAddSingleton<PortFactory>();
            descriptors.TryAddSingleton<PortManagerFactory>();
        }
        /// <summary>
        /// 提供网关设备管理能力
        /// </summary>
        internal void AddEdgeGatewayDevices()
        {
            descriptors.TryAddSingleton<DeviceFactory>();
            descriptors.TryAddSingleton<DeviceManagerFactory>();
        }
        /// <summary>
        /// 提供网关订阅管理能力
        /// </summary>
        internal void AddEdgeGatewaySubscriptions()
        {
            descriptors.TryAddSingleton<SubscriptionFactory>();
            descriptors.TryAddSingleton<SubscriptionManagerFactory>();
        }
        /// <summary>
        /// 提供网关数据点读取能力
        /// </summary>
        internal void AddEdgeGatewayReadings()
        {
            descriptors.TryAddSingleton<ReadingSinkBus>();
            descriptors.TryAddSingleton<IReadingSink, TestReadingSink>();
        }

        /// <summary>
        /// 提供网关事件订阅发布能力
        /// </summary>
        internal void AddEdgeGatewayEvents()
        {
            descriptors.TryAddSingleton<EventBus>();
            descriptors.TryAddSingleton<IEventPublisher>(sp => sp.GetRequiredService<EventBus>());
            descriptors.TryAddSingleton<IEventSubscriber>(sp => sp.GetRequiredService<EventBus>());
        }
    }
}
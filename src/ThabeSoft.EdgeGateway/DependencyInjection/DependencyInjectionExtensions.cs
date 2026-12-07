using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.DependencyInjection;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Readings;
using ThabeSoft.EdgeGateway.Subscription;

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
            // 网关配置
            descriptors.AddConfigurationMapper<GatewayOptions, GatewayOptionsMapper>();
            descriptors.AddSingleton<IGatewayOptionsLookup, GatewayOptionsLookup>();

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
    }
}
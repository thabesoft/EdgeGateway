using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Transports.Ethernet.Tcp;
using ThabeSoft.Transports.Ethernet.Udp;
using ThabeSoft.Transports.DependencyInjection;

namespace ThabeSoft.Transports.Ethernet.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加以太传输和配置解析能力
        /// </summary>
        public IServiceCollection AddEthernetTransport()
        {
            // 传输连接解析器
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ITransportConnectionResolver, TcpTransportConnectionResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ITransportConnectionResolver, UdpTransportConnectionResolver>());

            // 传输配置映射器
            descriptors.AddTransportConfigurationMapper<IpTransportDescriptorConfigurationMapper>();

            return descriptors;
        }
    }
}

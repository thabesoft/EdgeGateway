using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Transports.DependencyInjection;

namespace ThabeSoft.Transports.Serial.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加串行传输和配置解析能力
        /// </summary>
        public IServiceCollection AddSerialTransport()
        {
            // 传输连接解析器
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ITransportConnectionResolver, SerialTransportResolver>());
            // 传输配置映射器
            descriptors.AddTransportConfigurationMapper<SerialTransportDescriptorConfigurationMapper>();

            return descriptors;
        }
    }
}
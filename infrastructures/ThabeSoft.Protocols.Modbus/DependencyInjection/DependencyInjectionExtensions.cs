using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NModbus;
using ThabeSoft.Protocols.Accessor;
using ThabeSoft.Protocols.DependencyInjection;

namespace ThabeSoft.Protocols.Modbus.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加 Modbus 协议访问能力和配置解析能力
        /// </summary>
        public IServiceCollection AddModbusProtocol()
        {
            // 协议访问解析器
            descriptors.AddSingleton<IModbusFactory, ModbusFactory>();
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IProtocolAccessorResolver, ModbusProtocolAccessorResolver>());

            // 协议配置解析器
            descriptors.AddProtocolConfigMapper<ModbusProtocolDescriptorConfigurationMapper>();
            descriptors.AddProtocolAddressMapper<ModbusProtocolAddressConfigurationMapper>();

            return descriptors;
        }
    }
}
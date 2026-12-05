using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Configuration.Mapping.DependencyInjection;
using ThabeSoft.Protocols.Accessor;

namespace ThabeSoft.Protocols.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加协议工厂
        /// </summary>
        public IServiceCollection AddProtocolAccessorFactory()
        {
            descriptors.TryAddSingleton<IProtocolAccessorFactory, ProtocolAccessorFactory>();
            return descriptors;
        }


        /// <summary>
        /// 添加指定类型的协议配置映射器
        /// </summary>
        public IServiceCollection AddProtocolConfigMapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMapper>()
            where TMapper : class, IConfigurationMapper<ProtocolDescriptor>
        {
            descriptors.AddConfigurationMapper<ProtocolDescriptor, TMapper>();
            return descriptors;
        }

        /// <summary>
        /// 添加指定类型的协议地址配置映射器
        /// </summary>
        public IServiceCollection AddProtocolAddressMapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMapper>()
           where TMapper : class, IConfigurationMapper<ProtocolAddress>
        {
            descriptors.AddConfigurationMapper<ProtocolAddress, TMapper>();
            return descriptors;
        }
    }
}
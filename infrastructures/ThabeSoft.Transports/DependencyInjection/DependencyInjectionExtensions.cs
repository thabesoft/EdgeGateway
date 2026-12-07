using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Configuration.Mapping.DependencyInjection;

namespace ThabeSoft.Transports.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加传输模块
        /// </summary>
        public IServiceCollection AddTransport()
        {
            descriptors.TryAddSingleton<ITransportConnectionFactory, TransportConnectionFactory>();
            descriptors.AddConfigurationMapper<RetryDescriptor, RetryDescriptorConfigurationMapper>();

            return descriptors;
        }

        /// <summary>
        /// 添加测试传输模块
        /// </summary>
        public IServiceCollection AddTransportTesting()
        {
            descriptors.TryAddSingleton<ITransportConnectionFactory, FakeTransportConnectionFactory>();
            return descriptors;
        }


        /// <summary>
        /// 添加传输配置映射器
        /// </summary>
        public IServiceCollection AddTransportConfigurationMapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMapper>()
            where TMapper : class, IConfigurationMapper<TransportDescriptor>
        {
            descriptors.AddConfigurationMapper<TransportDescriptor, TMapper>();
            return descriptors;
        }
    }
}
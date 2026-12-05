using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Configuration.Mapping;

namespace ThabeSoft.Triggers.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加触发器配置映射器
        /// </summary>
        public IServiceCollection AddTriggerConfigMapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMapper>()
           where TMapper : class, IConfigurationMapper<TriggerDescriptor>
        {
            descriptors.AddSingleton<IConfigurationMapper<TriggerDescriptor>, TMapper>();
            return descriptors;
        }
    }
}
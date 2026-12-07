using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Configuration.Mapping;

namespace ThabeSoft.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public void AddConfigurationMapper<TOptions, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TMapper>()
            where TOptions : class
            where TMapper : class, IConfigurationMapper<TOptions>
        {
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigurationMapper<TOptions>, TMapper>());
        }
    }
}
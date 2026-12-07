using Microsoft.Extensions.DependencyInjection;

namespace ThabeSoft.Primitives.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        public IServiceCollection AddServiceFactory()
        {
            descriptors.AddSingleton<IServiceFactory, ServiceFactory>();
            return descriptors;
        }
    }
}
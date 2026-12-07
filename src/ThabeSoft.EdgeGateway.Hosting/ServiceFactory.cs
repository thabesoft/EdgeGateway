using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Primitives;

namespace ThabeSoft.EdgeGateway.Hosting;


internal sealed class ServiceFactory(IServiceProvider serviceProvider) : IServiceFactory
{
    public T Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(params object[] parameters)
    {
        return ActivatorUtilities.CreateInstance<T>(serviceProvider, parameters);
    }
}

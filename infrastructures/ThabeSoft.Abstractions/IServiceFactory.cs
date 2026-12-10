using System.Diagnostics.CodeAnalysis;

namespace ThabeSoft;


public interface IServiceFactory
{
    T Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(params object[] parameters);
}
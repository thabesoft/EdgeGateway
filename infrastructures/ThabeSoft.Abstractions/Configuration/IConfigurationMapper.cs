using Microsoft.Extensions.Configuration;

namespace ThabeSoft.Configuration.Mapping;


public interface IConfigurationMapper<T>
{
    bool CanMap(IConfiguration configuration);
    T Map(IConfiguration configuration);
}
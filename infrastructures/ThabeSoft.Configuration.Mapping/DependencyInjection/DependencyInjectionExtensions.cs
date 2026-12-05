using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

namespace ThabeSoft.Configuration.Mapping.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TOptions>(
            OptionsBuilder<TOptions> builder
        ) where TOptions : class
    {
        public OptionsBuilder<TOptions> MapConfiguration(string configSectionPath)
        {
            var descriptors = builder.Services;

            // 选项绑定
            descriptors.AddSingleton<IOptionsFactory<TOptions>>(sp =>
            {
                var section = sp.GetRequiredService<IConfiguration>().GetSection(configSectionPath);
                var mapper = sp.GetRequiredService<IConfigurationMapper<TOptions>>();
                var setups = sp.GetServices<IConfigureOptions<TOptions>>();
                var postConfigures = sp.GetServices<IPostConfigureOptions<TOptions>>();
                var validations = sp.GetServices<IValidateOptions<TOptions>>();

                return new MapperOptionsFactory<TOptions>(
                    configuration: section,
                    mapper: mapper,
                    setups: setups,
                    postConfigures: postConfigures,
                    validations: validations
                );
            });

            // 变更通知
            descriptors.AddSingleton<IOptionsChangeTokenSource<TOptions>, ConfigurationChangeTokenSource<TOptions>>(sp =>
                new ConfigurationChangeTokenSource<TOptions>(builder.Name, sp.GetRequiredService<IConfiguration>()));

            return builder;
        }
    }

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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThabeSoft.Configuration.Monitor;
using ThabeSoft.Configuration.Json;
using ThabeSoft.Configuration.Nodes;
using ThabeSoft.Configuration.Paths;
using Microsoft.Extensions.Logging;

namespace ThabeSoft.Configuration.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 提供Json动态解析能力
        /// </summary>
        public IServiceCollection AddJsonConfig()
        {
            // 配置路径解析
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigPathParser, ConfigPathParser>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigPathEvaluator, ConfigPathEvaluator>());

            // 配置序列化
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigSerializer, ConfigSerializer>());

            // 配置节点解析
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigNodeParser, JsonConfigNodeParser>());

            return descriptors;
        }

        /// <summary>
        /// 提供Json配置文件监视能力, 通过 <see cref="IConfigMonitor{T}"/> 拿到最新数据或者订阅更新
        /// </summary>
        public IServiceCollection AddJsonConfigMonitor<T>(string configFilePath, TimeSpan debouncePeriod)
        {
            var monitorDescriptor = ServiceDescriptor.Singleton<IConfigMonitor<T>>(sp =>
            {
                // 序列化
                var configSerializer = sp.GetRequiredService<IConfigSerializer>();
                // 文件监视
                var configFileWatcherLogger = sp.GetRequiredService<ILogger<ConfigFileWatcher>>();
                var configFileWatcher = new ConfigFileWatcher(configFilePath, configFileWatcherLogger) { Debounce = debouncePeriod };
                // 日志
                var configMonitorLogger = sp.GetRequiredService<ILogger<ConfigMonitor<T>>>();


                return new ConfigMonitor<T>(configSerializer, configFileWatcher, configMonitorLogger);
            });

            descriptors.Add(monitorDescriptor);

            return descriptors;
        }
    }
}
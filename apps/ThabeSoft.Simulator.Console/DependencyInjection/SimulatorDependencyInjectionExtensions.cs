using Microsoft.Extensions.DependencyInjection;
using ThabeSoft.EdgeGateway.Simulator.Configs;
using ThabeSoft.EdgeGateway.Simulator.Options;
using ThabeSoft.Simulator.Console.Configs;

namespace ThabeSoft.EdgeGateway.Simulator.DependencyInjection;


public static class SimulatorDependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加模拟器脚本模块
        /// </summary>
        public IServiceCollection AddSimulatorScript()
        {
            // Services
            descriptors.AddOptions<SimulatorOptions>()
                .BindConfiguration("Simulator");

            descriptors.AddSingleton<ConfigScriptRunner>();
            descriptors.AddHostedService<ConfigReloadListener>();

            return descriptors;
        }
    }
}
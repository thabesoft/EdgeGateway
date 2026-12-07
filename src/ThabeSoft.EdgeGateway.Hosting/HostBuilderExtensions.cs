using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using ThabeSoft.Codecs.DependencyInjection;
using ThabeSoft.Configuration;
using ThabeSoft.DependencyInjection;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.DependencyInjection;
using ThabeSoft.EdgeGateway.Hosting.HostedServices;
using ThabeSoft.Lifecycles.DependencyInjection;
using ThabeSoft.Protocols.DependencyInjection;
using ThabeSoft.Protocols.Modbus.DependencyInjection;
using ThabeSoft.Transports.DependencyInjection;
using ThabeSoft.Transports.Ethernet.DependencyInjection;
using ThabeSoft.Transports.Serial.DependencyInjection;
using ThabeSoft.Triggers.DependencyInjection;

namespace ThabeSoft.EdgeGateway.Hosting;


public static class HostBuilderExtensions
{
    extension(IHostBuilder builder)
    {
        public IHostBuilder UseEdgeGateway()
        {
            return builder
                .ConfigureAppConfiguration((_, builder) => builder
                    .AddJsonFile("appsettings.Gateway.json", optional: true, reloadOnChange: true))
                .ConfigureServices((_, descriptors) =>
                {
                    // 业务工厂
                    descriptors.AddServiceFactory();
                    // 事件总线
                    descriptors.AddEventBus();
                    // 生命周期
                    descriptors.AddLifecycles();
                    // 触发器
                    descriptors.AddTriggers();
                    // 编码器
                    descriptors.AddCodecs();
                    // 传输
                    descriptors.AddTransport();
                    descriptors.AddSerialTransport();    // 串行
                    descriptors.AddEthernetTransport();  // 以太
                    // 协议
                    descriptors.AddProtocol();
                    descriptors.AddModbusProtocol();  // Modbus


                    // 网关
                    descriptors.AddEdgeGateway();
                    descriptors.AddHostedService<LaunchHostedService>();

                    // 配置
                    descriptors.AddOptions<GatewayOptions>()
                        .MapConfiguration(GatewayOptions.SelectionPath);
                    descriptors.AddSingleton<GatewayOptionsMigrator>();
                    descriptors.AddHostedService<GatewayOptionsMonitorHostedService>();
                });
        }
    }
}
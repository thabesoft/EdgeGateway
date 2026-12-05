using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ThabeSoft.Codecs.DependencyInjection;
using ThabeSoft.Configuration.DependencyInjection;
using ThabeSoft.Configuration.Mapping.DependencyInjection;
using ThabeSoft.EdgeGateway.App.DependencyInjection;
using ThabeSoft.EdgeGateway.App.Desktop.DependencyInjection;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.DependencyInjection;
using ThabeSoft.Lifecycles.DependencyInjection;
using ThabeSoft.Protocols.DependencyInjection;
using ThabeSoft.Protocols.Modbus.DependencyInjection;
using ThabeSoft.Transports.DependencyInjection;
using ThabeSoft.Transports.Ethernet.DependencyInjection;
using ThabeSoft.Transports.Serial.DependencyInjection;
using ThabeSoft.Triggers.DependencyInjection;

namespace ThabeSoft.EdgeGateway.App.Desktop;


internal static class EdgeGatewayHost
{
    public static IHost Create()
    {
        return Host.CreateDefaultBuilder()
            .UseEdgeGatewayDesktopApp()
            .Build();
    }

    public static IHostBuilder UseEdgeGatewayDesktopApp(this IHostBuilder hostBuilder)
    {
        return hostBuilder
            .ConfigureAppConfiguration(builder => builder
                .AddJsonFile("appsettings.Gateway.json", optional: false, reloadOnChange: true))
            .ConfigureServices(descriptors =>
            {
                // Json配置解析
                descriptors.AddJsonConfig();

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
                descriptors.AddProtocolAccessorFactory();
                descriptors.AddModbusProtocol();  // Modbus

                // 网关
                descriptors.AddEdgeGateway();
                descriptors.AddEdgeGatewayHost();
                // 配置
                descriptors.AddOptions<GatewayOptions>()
                    .MapConfiguration(GatewayOptions.SelectionPath);

                // 客户端
                descriptors.AddEdgeGatewayApp();
                descriptors.AddEdgeGatewayAppDesktop();
            });
    }
}

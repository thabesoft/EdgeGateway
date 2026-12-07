using Avalonia;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ThabeSoft.EdgeGateway.App.DependencyInjection;
using ThabeSoft.EdgeGateway.App.Desktop.DependencyInjection;
using ThabeSoft.EdgeGateway.Hosting;
using ThabeSoft.Transports.DependencyInjection;

namespace ThabeSoft.EdgeGateway.App.Desktop;

static class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure(() => new App(CreateHost()))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    // 创建 Host
    public static IHost CreateHost()
    {
        return Host.CreateDefaultBuilder()
            .UseEdgeGateway()
            .ConfigureServices(x => x
                .AddEdgeGatewayApp()
                .AddEdgeGatewayAppDesktop()
                .AddEdgeGatewayAppDesign()
                )
            .Build();
    }
}

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ThabeSoft.EdgeGateway.Hosting.HostedServices;


internal sealed class LaunchHostedService(
        IGateway gateway,
        ILogger<LaunchHostedService> logger
    ) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogTrace("网关启动中");
        await gateway.StartAsync(cancellationToken);
        logger.LogTrace("网关已启动");
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogTrace("网关关闭中");
        await gateway.StopAsync(cancellationToken);
        logger.LogTrace("网关已关闭");
    }
}
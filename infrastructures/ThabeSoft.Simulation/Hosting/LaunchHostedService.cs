using Microsoft.Extensions.Hosting;
using ThabeSoft.Simulation;

namespace ThabeSoft.EdgeGateway.Hosting;


internal sealed class LaunchHostedService(ISimulator simulatorHost) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await simulatorHost.StartAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await simulatorHost.StopAsync(cancellationToken);
    }
}
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Hosting.Utilities;

namespace ThabeSoft.EdgeGateway.Hosting.HostedServices;


internal sealed class GatewayOptionsMonitorHostedService : IHostedService
{
    private readonly IOptionsMonitor<GatewayOptions> _monitor;
    private readonly GatewayOptionsMigrator _gatewayOptionsMigrator;
    private readonly SingleSlotTaskExecutor _singleSlotTaskExecutor;


    private bool _isStarted;
    private GatewayOptions? _current;
    private readonly IDisposable? _monitorDisposable;



    public GatewayOptionsMonitorHostedService(
            IOptionsMonitor<GatewayOptions> monitor,
            GatewayOptionsMigrator gatewayOptionsUpdater
        )
    {
        _monitor = monitor;
        _gatewayOptionsMigrator = gatewayOptionsUpdater;
        _singleSlotTaskExecutor = new();

        _monitorDisposable = monitor.OnChange(options =>
            _singleSlotTaskExecutor.Post(ct => ApplyAsync(options, ct)));
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _isStarted = true;
        _singleSlotTaskExecutor.Post(ct => ApplyAsync(_monitor.CurrentValue, ct));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _isStarted = false;
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _monitorDisposable?.DisposeSafely();
    }

    private async Task ApplyAsync(GatewayOptions config, CancellationToken cancellationToken = default)
    {
        if (!_isStarted) return;

        await _gatewayOptionsMigrator.MigrationAsync(_current, config, cancellationToken);
        _current = config;

        return;
    }
}
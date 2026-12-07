using Microsoft.Extensions.Logging;

namespace ThabeSoft.Transports;


internal sealed class FakeTransportConnectionFactory(ILoggerFactory loggerFactory) : ITransportConnectionFactory
{
    public ITransportConnection Create(TransportDescriptor descriptor)
    {
        var logger = loggerFactory.CreateLogger<FakeTransportConnection>();
        return new FakeTransportConnection(descriptor, logger);
    }
}

file sealed class FakeTransportConnection(TransportDescriptor descriptor, ILogger<FakeTransportConnection> logger) : ITransportConnection
{
    public ConnectionEndpoint Endpoint => descriptor.Endpoint;

    public ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("读取");
        return ValueTask.FromResult(0);
    }
    public ValueTask WriteAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("写入");
        return ValueTask.CompletedTask;
    }

    public ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("已启动");
        return ValueTask.CompletedTask;
    }

    public ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("已停止");
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        logger.LogInformation("释放");
        return ValueTask.CompletedTask;
    }
}
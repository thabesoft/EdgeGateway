using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ThabeSoft.Primitives;

namespace ThabeSoft.Configuration.Monitor;


internal sealed class ConfigMonitor<T> : IConfigMonitor<T>, IDisposable
{
    private readonly ConcurrentDictionary<Guid, Func<T, CancellationToken, ValueTask>> _handlers = [];
    private readonly IConfigSerializer _configSerializer;
    private readonly ConfigFileWatcher _fileWatcher;
    private readonly ILogger<ConfigMonitor<T>> _logger;


    public ConfigMonitor(
            IConfigSerializer configSerializer,
            ConfigFileWatcher fileWatcher,
            ILogger<ConfigMonitor<T>> logger
        )
    {
        _fileWatcher = fileWatcher;
        _logger = logger;
        fileWatcher.Changed += OnFileChanged;

        _configSerializer = configSerializer;
        _fileWatcher = fileWatcher;
    }

    public T? CurrentValue { get; private set; }


    public IDisposable OnChange(Func<T, CancellationToken, ValueTask> handler)
    {
        var id = Guid.NewGuid();
        _handlers[id] = handler;

        return Disposer.Create(static state => state.Handlers.TryRemove(state.Id, out _), (Handlers: _handlers, Id: id));
    }
    public void Dispose()
    {
        _fileWatcher.Changed -= OnFileChanged;
    }


    private async Task OnFileChanged(CancellationToken cancellationToken)
    {
        var newConfig = await _configSerializer.DeserializeFileAsync<T>(_fileWatcher.FilePath, cancellationToken);

        CurrentValue = newConfig;

        var tasks = _handlers.Values.Select(async x =>
        {
            try
            {
                await x.Invoke(newConfig, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "配置更新处理失败");
            }
        }).ToArray();

        await Task.WhenAll(tasks);
    }
}
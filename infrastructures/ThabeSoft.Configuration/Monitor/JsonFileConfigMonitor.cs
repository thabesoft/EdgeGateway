using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ThabeSoft.Primitives;

namespace ThabeSoft.Configuration.Monitor;


internal sealed class JsonFileConfigMonitor<T> : IConfigMonitor<T>, IAsyncDisposable
{
    private readonly ConcurrentDictionary<Guid, Func<T, CancellationToken, ValueTask>> _handlers = [];
    private readonly IConfigSerializer _configSerializer;
    private readonly ILogger<JsonFileConfigMonitor<T>> _logger;


    private readonly FileSystemWatcher _watcher;
    private SingleSlotTaskExecutor _singleSlotTaskExecutor;


    public JsonFileConfigMonitor(
            string filePath,
            IConfigSerializer configSerializer,
            ILogger<JsonFileConfigMonitor<T>> logger
        )
    {
        _logger = logger;
        _configSerializer = configSerializer;
        _singleSlotTaskExecutor = new SingleSlotTaskExecutor();

        // 文件监视
        var fullPath = Path.GetFullPath(filePath);
        var dir = Path.GetDirectoryName(fullPath);
        var fileName = Path.GetFileName(fullPath);
        _watcher = new FileSystemWatcher(dir, fileName)
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName,
            EnableRaisingEvents = true
        };

        _watcher.Changed += OnFileChanged;
        _watcher.Created += OnFileChanged;
        _watcher.Renamed += OnFileChanged;
    }


    public T? CurrentValue { get; private set; }


    public IDisposable OnChange(Func<T, CancellationToken, ValueTask> handler)
    {
        var id = Guid.NewGuid();
        _handlers[id] = handler;

        return Disposer.Create(static state => state.Handlers.TryRemove(state.Id, out _), (Handlers: _handlers, Id: id));
    }
    public async ValueTask DisposeAsync()
    {
        _watcher.Changed -= OnFileChanged;
        _watcher.Created -= OnFileChanged;
        _watcher.Renamed -= OnFileChanged;

        _watcher.EnableRaisingEvents = false;
        _watcher?.DisposeSafely(_logger);

        await _singleSlotTaskExecutor.DisposeSafelyAsync(_logger);
    }



    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        _singleSlotTaskExecutor.Post(OnFileChanged);
    }
    private async Task OnFileChanged(CancellationToken cancellationToken)
    {
        var newConfig = await _configSerializer.DeserializeFileAsync<T>(_watcher.Path, cancellationToken);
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
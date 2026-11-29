using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ThabeSoft.Primitives;

namespace ThabeSoft.Triggers;


internal sealed class TriggerScheduler(
        ITriggerFactory triggerFactory,
        ILoggerFactory loggerFactory
    ) : ITriggerScheduler
{
    private readonly ConcurrentDictionary<TriggerDescriptor, TriggerBatchPublisher> _ticks = [];

    public IDisposable Register(TriggerDescriptor triggerDescriptor, Func<CancellationToken, ValueTask> onTickAsync)
    {
        var method = _ticks.GetOrAdd(triggerDescriptor, x =>
        {
            var trigger = triggerFactory.Create(x);
            var logger = loggerFactory.CreateLogger<TriggerBatchPublisher>();

            return new TriggerBatchPublisher(trigger, logger);
        });

        return method.Subcribe(onTickAsync);
    }
}

/// <summary>
/// 一个触发器的批量发布器。
/// <para>
/// 采用 <b>跳过（skip）</b> 语义：上一轮 tick 尚未执行完毕时，新到来的 tick 直接丢弃并计数，
/// 不会堆积也不会中途取消。原因是底层协议（如 NModbus）的读取不可取消，
/// 取消只会让上层提前返回、而阻塞的读取仍在进行，进而导致线程池耗尽与帧错位。
/// </para>
/// </summary>
internal sealed class TriggerBatchPublisher : IAsyncDisposable
{
    private readonly TriggerTickCollection _tickCollection;
    private readonly ITrigger _trigger;
    private readonly ILogger<TriggerBatchPublisher> _logger;
    private readonly Task _loopTask;
    private readonly CancellationTokenSource _loopTaskCts = new();

    /// <summary>0 = 空闲，1 = 有 tick 正在执行</summary>
    private int _inFlight;
    private long _skippedTicks;
    private Task? _currentTick;


    public TriggerBatchPublisher(ITrigger trigger, ILogger<TriggerBatchPublisher> logger)
    {
        _trigger = trigger;
        _logger = logger;
        _tickCollection = new(logger);
        _loopTask = LoopAsync(_loopTaskCts.Token);
    }

    /// <summary>被跳过（因上一轮未完成）的 tick 次数，可用于诊断采集是否跟得上周期。</summary>
    public long SkippedTicks => Interlocked.Read(ref _skippedTicks);


    public IDisposable Subcribe(Func<CancellationToken, ValueTask> onTick)
    {
        return _tickCollection.Add(onTick);
    }

    private async Task LoopAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!await _trigger.WaitForNextTickAsync(cancellationToken))
                    return;

                // 上一轮还没跑完 → 跳过本轮，绝不堆积
                if (Interlocked.Exchange(ref _inFlight, 1) == 1)
                {
                    var skipped = Interlocked.Increment(ref _skippedTicks);
                    if (skipped == 1 || skipped % 100 == 0)
                        _logger.LogWarning("触发器 tick 被跳过，上一轮尚未执行完成（累计 {Skipped} 次）", skipped);
                    continue;
                }

                _currentTick = RunTickAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // 正常退出
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "触发器主循环异常终止");
        }
    }

    private async Task RunTickAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _tickCollection.ExecuteAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "本轮 tick 执行失败");
        }
        finally
        {
            Interlocked.Exchange(ref _inFlight, 0);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _loopTaskCts.CancelAsync();
        try
        {
            await _loopTask;
        }
        catch (OperationCanceledException)
        {

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "触发器主循环释放异常");
        }

        _loopTaskCts.TryDispose(_logger);
    }
}

/// <summary>
/// 保存同一触发器下的全部回调，并按轮次并发执行。
/// 回调本身已是异步的，直接调用即可，无需 <c>Task.Run</c> 额外占用线程池线程。
/// </summary>
internal sealed class TriggerTickCollection(ILogger logger)
{
    private readonly object _lock = new();
    private readonly List<Registration> _registrations = [];
    private volatile Func<CancellationToken, ValueTask>[] _tickSnapshots = [];


    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var snapshot = _tickSnapshots;
        if (snapshot.Length == 0)
            return Task.CompletedTask;

        if (snapshot.Length == 1)
            return InvokeSafeAsync(snapshot[0], cancellationToken);

        var tasks = new Task[snapshot.Length];
        for (int i = 0; i < snapshot.Length; i++)
        {
            try
            {
                tasks[i] = InvokeSafeAsync(snapshot[i], cancellationToken);
            }
            catch (Exception ex)
            {
                // 同步抛出也不能漏掉后续回调
                logger.LogError(ex, "tick 回调同步异常");
                tasks[i] = Task.FromException(ex);
            }
        }

        return Task.WhenAll(tasks);
    }

    private async Task InvokeSafeAsync(Func<CancellationToken, ValueTask> handler, CancellationToken cancellationToken)
    {
        try
        {
            await handler.Invoke(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // 归一取消，不视为错误
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "tick 回调执行异常");
        }
    }

    public IDisposable Add(Func<CancellationToken, ValueTask> onTick)
    {
        var registration = new Registration(onTick);
        lock (_lock)
        {
            _registrations.Add(registration);
            _tickSnapshots = [.. _registrations.Select(x => x.Handler)];
        }

        return new Releaser(() =>
        {
            lock (_lock)
            {
                if (_registrations.Remove(registration))
                    _tickSnapshots = [.. _registrations.Select(x => x.Handler)];
            }
        });
    }

    private sealed record Registration(Func<CancellationToken, ValueTask> Handler);

    private sealed class Releaser(Action action) : IDisposable
    {
        private int _disposed;
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0) action();
        }
    }
}

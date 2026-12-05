using ThabeSoft.Primitives;

namespace ThabeSoft.EdgeGateway.Configuration.Diff;


/// <summary>
/// 单槽任务执行器, 仅执行第一个传入和最后一次传入的任务, 中间的任务会被丢弃
/// </summary>
internal sealed class SingleSlotTaskExecutor : IAsyncDisposable
{
    private TaskItem? _pendingTask;
    private readonly SemaphoreSlim _signal = new(0, 1);
    private object _lock = new();

    private readonly Task _consumerTask;
    private readonly CancellationTokenSource _cts = new();


    public SingleSlotTaskExecutor(CancellationToken externalToken = default)
    {
        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken, _cts.Token);
        _consumerTask = ConsumeAsync(linkedCts.Token);
    }


    public void Post(Func<CancellationToken, Task> handler, Action<Exception>? exceptionCallback = null)
    {
        ObjectDisposedException.ThrowIf(_cts.IsCancellationRequested, this);

        lock (_lock)
        {
            _pendingTask = new TaskItem(handler, exceptionCallback);
        }
        _signal.Release();
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();
        _signal.Release();

        try
        {
            await _consumerTask;
        }
        catch (OperationCanceledException) { /* 正常退出 */ }

        _cts.Dispose();
        _signal.Dispose();
    }


    private async Task ConsumeAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _signal.WaitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                break; // 被取消，退出循环
            }

            TaskItem? taskToRun = null;

            // 获取下一个任务
            lock (_lock)
            {
                if (_pendingTask.HasValue)
                {
                    taskToRun = _pendingTask.Value;
                    _pendingTask = null;
                }
            }

            // 执行任务
            if (taskToRun.HasValue)
            {
                await taskToRun.Value.InvokeAsync(cancellationToken);
            }
        }
    }

    private readonly record struct TaskItem(Func<CancellationToken, Task> task, Action<Exception>? errorCallback = null)
    {
        public async Task InvokeAsync(CancellationToken cancellationToken)
        {
            try
            {
                await task.Invoke(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // 正常取消
            }
            catch (Exception ex)
            {
                errorCallback?.Invoke(ex);
            }
        }
    }
}
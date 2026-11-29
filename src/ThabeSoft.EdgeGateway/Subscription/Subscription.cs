using Microsoft.Extensions.Logging;
using ThabeSoft.EdgeGateway.Readings;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives;
using ThabeSoft.Primitives.Guard;
using ThabeSoft.Protocols;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.Subscription;


internal sealed class Subscription<T>(SubscriptionDependencies<T> dependencies) :
    ISubscription<T>, IAsyncDisposable
    where T : notnull
{
    private DisposeFlag _disposeFlag = new();
    private IDisposable? _triggerTick;


    public SubscriptionId Id { get; } = dependencies.Descriptor.Id;
    public ProtocolAddress Address { get; } = dependencies.Descriptor.Tag.Address;
    public Reading<T>? Latest => dependencies.ReadingSource.Latest;
    Reading? ISubscription.Latest => dependencies.ReadingSource.Latest;
    public IObservable<Reading<T>> Update => dependencies.ReadingObservable;
    IObservable<Reading> ISubscription.Update => dependencies.ReadingObservable;
    public LifecycleState State => dependencies.StateMachine.State;


    public ValueTask StartAsync(CancellationToken cancellationToken = default)
    {
        _disposeFlag.ThrowIfDisposed(this);
        return dependencies.StateMachine.TransitionToRunningAsync(OnStartAsync, cancellationToken);
    }
    public ValueTask StopAsync(CancellationToken cancellationToken = default)
    {
        _disposeFlag.ThrowIfDisposed(this);
        return dependencies.StateMachine.TransitionToStoppedAsync(OnStopAsync, cancellationToken);
    }
    public async ValueTask DisposeAsync()
    {
        if (!_disposeFlag.TryMarkDisposed()) return;

        _triggerTick?.TryDispose(dependencies.Logger);


        if (dependencies.OnDispose is null) return;
        try { await dependencies.OnDispose.Invoke(); }
        catch (Exception ex) { dependencies.Logger.LogError(ex, "订阅释放回调异常"); }
    }


    private ValueTask OnStartAsync(CancellationToken cancellationToken)
    {
        if (dependencies.DeviceState.State is not (LifecycleState.Starting or LifecycleState.Running))
            throw new InvalidOperationException("设备未启动");

        _triggerTick?.Dispose();
        _triggerTick = dependencies.TriggerScheduler.Register(dependencies.Descriptor.Trigger, ReadingUpdateAsync);

        return ValueTask.CompletedTask;
    }
    private ValueTask OnStopAsync(CancellationToken cancellationToken)
    {
        _triggerTick?.Dispose();
        return ValueTask.CompletedTask;
    }

    private async ValueTask ReadingUpdateAsync(CancellationToken cancellationToken)
    {
        if (State is not LifecycleState.Running) return;

        try
        {
            // ReadingSource 内部已把读取异常降级为 Reading.Bad，这里只可能收到取消
            var reading = await dependencies.ReadingSource.ReadAsync(cancellationToken);
            dependencies.ReadingObservable.OnNext(reading);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // 调度器停止时的正常取消：保留触发器注册，等 OnStop/Dispose 统一释放。
            // 不能在这里 Dispose _triggerTick —— 回调运行在触发器的 tick 里，
            // 释放自身注册会与正在执行的 tick 竞争。
        }
        catch (Exception ex)
        {
            // 单次采集失败不应终止订阅：推送一条 Bad 读数（携带最后一次好值），
            // 下一轮 tick 继续重试，由重连/退避机制负责恢复链路。
            dependencies.Logger.LogError(ex, "订阅 {SubscriptionId} 采集异常，已降级为 Bad 读数", Id);
            dependencies.ReadingObservable.OnNext(Reading.Bad(GetLatestValue()));
        }
    }

    private T GetLatestValue() => Latest is null ? default! : Latest.Value.Value;
}

internal sealed class SubscriptionDependencies<T> where T : notnull
{
    // Device
    public required ILifecycleStateable DeviceState { get; init => field = value.Required(); }

    // Subscription
    public required SubscriptionDescriptor<T> Descriptor { get; init => field = value.Required(); }
    public required ReadingSource<T> ReadingSource { get; init => field = value.Required(); }
    public required ReadingObservable<T> ReadingObservable { get; init => field = value.Required(); }
    public required ILifecycleStateMachine StateMachine { get; init => field = value.Required(); }


    // Services
    public required ITriggerScheduler TriggerScheduler { get; init => field = value.Required(); }
    public required Func<ValueTask> OnDispose { get; init => field = value.Required(); }
    public required ILogger<Subscription<T>> Logger { get; init => field = value.Required(); }
}
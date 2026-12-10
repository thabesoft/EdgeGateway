using ThabeSoft.Guard;

namespace ThabeSoft.Lifecycles.StateMachines;


public abstract record class LifecycleStateMachineDescriptor
{
    /// <summary>
    /// 启动最大耗时
    /// </summary>
    public TimeSpan StartTimeout { get; init => field = value.Positive(); } = DefaultStartTimeout;

    /// <summary>
    /// 停止最大耗时
    /// </summary>
    public TimeSpan StopTimeout { get; init => field = value.Positive(); } = DefaultStopTimeout;

    /// <summary>
    /// 终止最大耗时
    /// </summary>
    public TimeSpan TerminatingTimeout { get; init => field = value.Positive(); } = DefaultTerminatingTimeout;

    /// <summary>
    /// 执行方法最大耗时
    /// </summary>
    public TimeSpan ExecuteTimeout { get; init => field = value.Positive(); } = DefaultExecuteTimeout;

    /// <summary>
    /// 状态切换最大时长
    /// </summary>
    public TimeSpan TransitionWaitTimeout { get; init => field = value.Positive(); } = DefaultTransitionWaitTimeout;



    public static TimeSpan DefaultStartTimeout { get; } = TimeSpan.FromSeconds(30);
    public static TimeSpan DefaultStopTimeout { get; } = TimeSpan.FromSeconds(15);
    public static TimeSpan DefaultTerminatingTimeout { get; } = TimeSpan.FromSeconds(5);
    public static TimeSpan DefaultExecuteTimeout { get; } = TimeSpan.FromSeconds(5);
    public static TimeSpan DefaultTransitionWaitTimeout { get; } = TimeSpan.FromSeconds(5);
}


public sealed record class RetryableLifecycleStateMachineDescriptor : LifecycleStateMachineDescriptor;
public sealed record class StrictLifecycleStateMachineDescriptor : LifecycleStateMachineDescriptor;
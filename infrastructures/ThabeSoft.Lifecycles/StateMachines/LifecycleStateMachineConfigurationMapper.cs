using Microsoft.Extensions.Configuration;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Guard;

namespace ThabeSoft.Lifecycles.StateMachines;

internal class LifecycleStateMachineConfigurationMapper : IConfigurationMapper<LifecycleStateMachineDescriptor>
{
    public bool CanMap(IConfiguration configuration)
    {
        var type = configuration.GetSection("Type").Value
            ?.ToEnum<LifecycleStateMachineType>();

        return type is not null;
    }

    public LifecycleStateMachineDescriptor Map(IConfiguration configuration)
    {
        var type = configuration.GetSection("Type").Value.Required()
            .ToEnum<LifecycleStateMachineType>();

        var startTimeout = configuration.GetSection(nameof(LifecycleStateMachineDescriptor.StartTimeout)).Value
            ?.ToTimeSpan()
            ?? LifecycleStateMachineDescriptor.DefaultStartTimeout;

        var stopTimeout = configuration.GetSection(nameof(LifecycleStateMachineDescriptor.StopTimeout)).Value
            ?.ToTimeSpan()
            ?? LifecycleStateMachineDescriptor.DefaultStopTimeout;

        var terminatingTimeout = configuration.GetSection(nameof(LifecycleStateMachineDescriptor.TerminatingTimeout)).Value
            ?.ToTimeSpan()
            ?? LifecycleStateMachineDescriptor.DefaultTerminatingTimeout;

        var executeTimeout = configuration.GetSection(nameof(LifecycleStateMachineDescriptor.ExecuteTimeout)).Value
            ?.ToTimeSpan()
            ?? LifecycleStateMachineDescriptor.DefaultExecuteTimeout;

        var transitionWaitTimeout = configuration.GetSection(nameof(LifecycleStateMachineDescriptor.TransitionWaitTimeout)).Value
           ?.ToTimeSpan()
           ?? LifecycleStateMachineDescriptor.DefaultTransitionWaitTimeout;


        return type switch
        {
            LifecycleStateMachineType.Strict => new StrictLifecycleStateMachineDescriptor()
            {
                StartTimeout = startTimeout,
                StopTimeout = stopTimeout,
                TerminatingTimeout = terminatingTimeout,
                ExecuteTimeout = executeTimeout,
                TransitionWaitTimeout = transitionWaitTimeout
            },
            LifecycleStateMachineType.Retryable => new RetryableLifecycleStateMachineDescriptor()
            {
                StartTimeout = startTimeout,
                StopTimeout = stopTimeout,
                TerminatingTimeout = terminatingTimeout,
                ExecuteTimeout = executeTimeout,
                TransitionWaitTimeout = transitionWaitTimeout
            },
            _ => throw new InvalidOperationException("不支持的生命周期状态机"),
        };
    }

    private enum LifecycleStateMachineType
    {
        Strict,
        Retryable
    }
}
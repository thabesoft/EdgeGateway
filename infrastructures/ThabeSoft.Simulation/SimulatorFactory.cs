using Microsoft.Extensions.Logging;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.Collections;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Simulation;


internal sealed class SimulatorFactory(
        SimulationPortFactory portFactory,
        ILifecycleBatchExecutorFactory lifecycleBatchExecutorFactory,
        ILifecycleStateMachineFactory lifecycleStateMachineFactory,
        ILoggerFactory loggerFactory
    )
{
    public Simulator Create(in SimulatorCreationArgs args)
    {
        var simulatorArgs = new SimulatorArgs()
        {
            SimulatorStateMachine = args.SimulatorStateMachine,

            PortFactory = portFactory,
            PortBatchExecutor = args.PortBatchExecutor,
            PortStateMachine = args.PortStateMachine,

            DeviceStateMachine = args.DeviceStateMachine,
            DeviceBatchExecutor = args.DeviceBatchExecutor,

            LifecycleBatchExecutorFactory = lifecycleBatchExecutorFactory,
            LifecycleStateMachineFactory = lifecycleStateMachineFactory,
            Logger = loggerFactory.CreateLogger<Simulator>()
        };

        return new(simulatorArgs);
    }
}

public sealed class SimulatorCreationArgs
{
    public LifecycleStateMachineDescriptor SimulatorStateMachine { get; init => field = value.Required(); } = Lifecycle.RetryableStateMachine();

    public LifecycleBatchExecutorDescriptor PortBatchExecutor { get; init => field = value.Required(); } = Lifecycle.BatchExecutor();
    public LifecycleStateMachineDescriptor PortStateMachine { get; init => field = value.Required(); } = Lifecycle.RetryableStateMachine();

    public LifecycleBatchExecutorDescriptor DeviceBatchExecutor { get; init => field = value.Required(); } = Lifecycle.BatchExecutor();
    public LifecycleStateMachineDescriptor DeviceStateMachine { get; init => field = value.Required(); } = Lifecycle.RetryableStateMachine();
}

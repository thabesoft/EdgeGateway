using ThabeSoft.Lifecycles;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Transports;
using ThabeSoft.EdgeGateway.Options;

namespace ThabeSoft.EdgeGateway;


public interface IGateway : ILifecycleWithState
{
    IReadOnlyDictionary<PortId, IPort> Ports { get; }

    ValueTask<IPort> AddPortAsync(PortDescriptor descriptor, CancellationToken cancellationToken = default);
    ValueTask<bool> RemovePortAsync(PortId id, CancellationToken cancellationToken = default);
}

public static class GatewayExtensions
{
    extension(IGateway gateway)
    {
        public ValueTask<IPort> AddPortAsync(PortId id, TransportDescriptor transportDescriptor, CancellationToken cancellationToken = default) =>
            gateway.AddPortAsync(new PortDescriptor() { Transport = transportDescriptor, Id = id });
        public ValueTask<IPort> AddPortAsync(TransportDescriptor transportDescriptor, CancellationToken cancellationToken = default) =>
            gateway.AddPortAsync(PortId.Create(), transportDescriptor);

        public async ValueTask<IPort> AddPortAsync(PortOptions options, CancellationToken cancellationToken = default)
        {
            var port = await gateway.AddPortAsync(options.Descriptor, cancellationToken);

            foreach (var deviceOptions in options.Devices)
                await port.AddDeviceAsync(deviceOptions, cancellationToken);

            return port;
        }
    }
}
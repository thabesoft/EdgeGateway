using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.Lifecycles;
using ThabeSoft.Protocols;
using ThabeSoft.Transports;

namespace ThabeSoft.EdgeGateway.Ports;


public interface IPort : ILifecycleWithState
{
    PortId Id { get; }
    ConnectionEndpoint Endpoint { get; }
    IReadOnlyDictionary<DeviceId, IDevice> Devices { get; }

    ValueTask<IDevice> AddDeviceAsync(DeviceDescriptor deviceDescriptor, CancellationToken cancellationToken = default);
    ValueTask<bool> RemoveDeviceAsync(DeviceId deviceId, CancellationToken cancellationToken = default);
}


public static class PortExtensions
{
    extension(IPort port)
    {
        public ValueTask<IDevice> AddDeviceAsync(DeviceId deviceId, ProtocolDescriptor protocol, CancellationToken cancellationToken = default) =>
            port.AddDeviceAsync(new DeviceDescriptor() { Id = deviceId, Protocol = protocol }, cancellationToken);
        public ValueTask<IDevice> AddDeviceAsync(ProtocolDescriptor protocol, CancellationToken cancellationToken = default) =>
            port.AddDeviceAsync(DeviceId.Create(), protocol, cancellationToken);


        public async ValueTask<IDevice> AddDeviceAsync(DeviceOptions options, CancellationToken cancellationToken = default)
        {
            var device = await port.AddDeviceAsync(options.Descriptor, cancellationToken);

            foreach (var subscriptionOptions in options.Subscriptions)
                await device.AddSubscriptionAsync(subscriptionOptions, cancellationToken);

            return device;
        }
    }
}
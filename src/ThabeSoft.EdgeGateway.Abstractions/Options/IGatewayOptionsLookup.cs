using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Subscription;

namespace ThabeSoft.EdgeGateway.Options;


public interface IGatewayOptionsLookup
{
    DeviceOptions? FindDevice(PortId portId, DeviceId deviceId);
    PortOptions? FindPort(PortId portId);
    SubscriptionOptions? FindSubscription(PortId portId, DeviceId deviceId, SubscriptionId subscriptionId);
}

using Microsoft.Extensions.Options;
using System.Collections.Frozen;
using ThabeSoft.EdgeGateway.Configuration;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Primitives;

namespace ThabeSoft.EdgeGateway.Options;


internal sealed class GatewayOptionsLookup : IGatewayOptionsLookup, IDisposable
{
    private readonly object _changeLock = new();
    private DisposeFlag _disposeFlag = new();
    private readonly IDisposable? _changeCallbackDisposable;

    private FrozenDictionary<PortId, PortOptions> _ports = [];
    private FrozenDictionary<(PortId, DeviceId), DeviceOptions> _devices = [];
    private FrozenDictionary<(PortId, DeviceId, SubscriptionId), SubscriptionOptions> _subscriptions = [];


    public GatewayOptionsLookup(IOptionsMonitor<GatewayOptions> options)
    {
        _changeCallbackDisposable = options.OnChange(Change);
        Change(options.CurrentValue);
    }


    public PortOptions? FindPort(PortId portId)
    {
        _disposeFlag.ThrowIfDisposed(this);

        lock (_changeLock)
        {
            return _ports.TryGetValue(portId, out var options) ? options : default;
        }
    }
    public DeviceOptions? FindDevice(PortId portId, DeviceId deviceId)
    {
        _disposeFlag.ThrowIfDisposed(this);

        lock (_changeLock)
        {
            return _devices.TryGetValue((portId, deviceId), out var options) ? options : default;
        }
    }
    public SubscriptionOptions? FindSubscription(PortId portId, DeviceId deviceId, SubscriptionId subscriptionId)
    {
        _disposeFlag.ThrowIfDisposed(this);

        lock (_changeLock)
        {
            return _subscriptions.TryGetValue((portId, deviceId, subscriptionId), out var options) ? options : default;
        }
    }

    private void Change(GatewayOptions options)
    {
        _disposeFlag.ThrowIfDisposed(this);

        lock (_changeLock)
        {
            Dictionary<PortId, PortOptions> ports = [];
            Dictionary<(PortId, DeviceId), DeviceOptions> devices = [];
            Dictionary<(PortId, DeviceId, SubscriptionId), SubscriptionOptions> subscriptions = [];

            foreach (var port in options.Ports)
            {
                var portId = port.Descriptor.Id;
                ports[portId] = port;

                foreach (var device in port.Devices)
                {
                    var deviceId = device.Descriptor.Id;
                    devices[(portId, deviceId)] = device;

                    foreach (var subscription in device.Subscriptions)
                    {
                        var subscriptionId = subscription.Descriptor.Id;
                        subscriptions[(portId, deviceId, subscriptionId)] = subscription;
                    }
                }
            }

            _ports = ports.ToFrozenDictionary();
            _devices = devices.ToFrozenDictionary();
            _subscriptions = subscriptions.ToFrozenDictionary();
        }
    }

    public void Dispose()
    {
        if (_disposeFlag.TryMarkDisposed())
        {
            _changeCallbackDisposable?.DisposeSafely();
            _ports = [];
            _devices = [];
            _subscriptions = [];
        }
    }
}
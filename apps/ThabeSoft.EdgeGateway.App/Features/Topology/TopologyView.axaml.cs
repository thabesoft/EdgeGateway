using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using ThabeSoft.Codecs;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Protocols.Modbus;
using ThabeSoft.Transports.Ethernet;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.App.Features.Topology;

public partial class TopologyView : UserControl
{
    public TopologyView()
    {
        InitializeComponent();
        InitDataContext();
    }

    private async void InitDataContext()
    {
        if (!Design.IsDesignMode) return;

        await App.TryExecuteAsync<IServiceProvider>(async (sp, ct) =>
        {
            var gateway = sp.GetRequiredService<IGateway>();
            var port = await gateway.AddPortAsync(Ethernet.Tcp(IPAddress.Loopback, 2333), ct);
            var device = await port.AddDeviceAsync(Modbus.Ip, ct);
            var subscription = await device.AddSubscriptionAsync(Modbus.HoldingRegister(1, 0, Codec.DoubleBigEndian), Trigger.Interval(100), ct);

            DataContext = App.GetServices<TopologyViewModel>();
        });
    }
}
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Net;
using ThabeSoft.Codecs;
using ThabeSoft.Codecs.DependencyInjection;
using ThabeSoft.EdgeGateway;
using ThabeSoft.EdgeGateway.DependencyInjection;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Lifecycles;
using ThabeSoft.Lifecycles.DependencyInjection;
using ThabeSoft.Protocols;
using ThabeSoft.Protocols.Accessor;
using ThabeSoft.Protocols.DependencyInjection;
using ThabeSoft.Protocols.Modbus;
using ThabeSoft.Protocols.Modbus.DependencyInjection;
using ThabeSoft.Simulation;
using ThabeSoft.Transports.DependencyInjection;
using ThabeSoft.Transports.Ethernet;
using ThabeSoft.Transports.Ethernet.DependencyInjection;
using ThabeSoft.Triggers;
using ThabeSoft.Triggers.DependencyInjection;
using ThabeSoft.EdgeGateway.Hosting;
using ThabeSoft.Simulation.DependencyInjection;

namespace ThabeSoft.IntegrationTests;


[TestClass]
public class GatewayIntegrationTests
{
    private IHost? _app;

    private readonly IpTransportDescriptor _transportDescriptor = Ethernet.Tcp(IPAddress.Loopback, 2334);
    private readonly ProtocolDescriptor _protocolDescriptor = Modbus.Ip;
    private readonly DataAccessDescriptor<double> _tag = Modbus.HoldingRegister(1, 0, Codec.DoubleBigEndian);
    private readonly TriggerDescriptor _trigger = Trigger.Interval(500);


    protected IGateway Gateway { get; private set; } = null!;
    protected ISimulator Simulator { get; private set; } = null!;


    [TestInitialize]
    public async Task Init()
    {
        _app = Host.CreateDefaultBuilder()
            .ConfigureLogging(x => x.SetMinimumLevel(LogLevel.Trace))
            .ConfigureAppConfiguration(x => x
                .AddJsonFile("gateway.test.json"))
            .UseEdgeGateway()
            .ConfigureServices(x => x
                .AddSimulation()
                .AddSimulationHost()
                .AddModbusSimulator()
                )
            .Build();

        Gateway = _app.Services.GetRequiredService<IGateway>();
        Simulator = _app.Services.GetRequiredService<ISimulator>();

        await Task.CompletedTask;
    }

    [TestCleanup]
    public void Cleanup()
    {
        _app?.Dispose();
    }

    [TestMethod]
    public async Task StartGateway()
    {
        await StartSimulatorAsync();

        ConcurrentQueue<double> values = [];

        var port = await Gateway.AddPortAsync(_transportDescriptor, TestContext.CancellationToken);
        var device = await port.AddDeviceAsync(new DeviceDescriptor() { Protocol = _protocolDescriptor }, TestContext.CancellationToken);
        ISubscription<double> subscription = await device.AddSubscriptionAsync(_tag, _trigger, TestContext.CancellationToken);
        subscription.Subscribe(x =>
        {
            values.Enqueue(x.Value);
            TestContext.WriteLine(x.ToString());
        });

        await Gateway.StartAsync(TestContext.CancellationToken);
        await Task.Delay(TimeSpan.FromSeconds(5), TestContext.CancellationToken);

        Assert.IsGreaterThan(0, values.Count);
    }

    private async Task StartSimulatorAsync()
    {
        await Simulator.StartAsync(TestContext.CancellationToken);

        var port = Simulator.AddPort(Simulation.Simulation.ModbusIpPort(_transportDescriptor));
        var device = await port.AddDeviceAsync(Simulation.Simulation.ModbusDevice(1), TestContext.CancellationToken);
        await device.ValueAsync(_tag, _trigger, Simulation.Simulation.SineWaveValue(1, 0.1), TestContext.CancellationToken);

        await port.StartAsync(TestContext.CancellationToken);

        Assert.AreEqual(LifecycleState.Running, device.State);
        Assert.AreEqual(LifecycleState.Running, port.State);
    }


    public TestContext TestContext { get; set; }
}

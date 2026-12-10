using System.Net;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Options;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Protocols.Modbus;
using ThabeSoft.Transports.Ethernet;
using ThabeSoft.Transports.Serial;
using ThabeSoft.Triggers;

namespace ThabeSoft.UnitTests.Options;


[TestClass]
public class GatewayOptionsDiffTests
{
    [TestMethod]
    public async Task TestMethod1()
    {
        var (old, @new) = GetMockOptions();
        var results = old.Difference(@new).ToArray();


        foreach (var i in results)
        {
            TestContext.WriteLine(i.ToString());
        }
    }

    private static (GatewayOptions Old, GatewayOptions New) GetMockOptions()
    {
        var old = new GatewayOptions()
        {
            Ports =
            [
                new PortOptions()
                {
                    Name = "未命名端口",
                    Descriptor = new PortDescriptor()
                    {
                        Id = PortId.From("TestPortId"),
                        Transport = Ethernet.Tcp(IPAddress.Loopback, 1234)
                    },
                    Devices =
                    [
                        new DeviceOptions()
                        {
                            Name = "未命名设备",
                            Descriptor = new DeviceDescriptor()
                            {
                                Id = DeviceId.From("TestDeviceId"),
                                Protocol = Modbus.Ip
                            },
                            Subscriptions =
                            [
                                new SubscriptionOptions()
                                {
                                    Name = "未命名订阅",
                                    Descriptor = Subscription.Create
                                    (
                                        id: SubscriptionId.From("TestSubscriptionId"),
                                        tag: Modbus.Coil(1, 0),
                                        trigger: Trigger.Interval(100)
                                    )
                                }
                            ]
                        }
                    ]
                }
            ]
        };

        var @new = new GatewayOptions()
        {
            Ports =
            [
                new PortOptions()
                {
                    Name = "未命名端口",
                    Descriptor = new PortDescriptor()
                    {
                        Id = PortId.From("TestPortId"),
                        Transport = Serial.Port("Com2")
                    },
                    Devices =
                    [
                        new DeviceOptions()
                        {
                            Name = "未命名设备",
                            Descriptor = new DeviceDescriptor()
                            {
                                Id = DeviceId.From("TestDeviceId"),
                                Protocol = Modbus.Rtu
                            },
                            Subscriptions =
                            [
                                new SubscriptionOptions()
                                {
                                    Name = "未命名订阅",
                                    Descriptor = Subscription.Create
                                    (
                                        id: SubscriptionId.From("TestSubscriptionId"),
                                        tag: Modbus.Coil(1, 0),
                                        trigger: Trigger.Interval(105)
                                    )
                                }
                            ]
                        }
                    ]
                }
            ]
        };

        return (old, @new);
    }

    public TestContext TestContext { get; set; }
}

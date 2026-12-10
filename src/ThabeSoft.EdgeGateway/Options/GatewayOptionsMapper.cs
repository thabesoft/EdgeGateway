using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections;
using ThabeSoft.Codecs;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.EdgeGateway.Subscription;
using ThabeSoft.Guard;
using ThabeSoft.Lifecycles.Collections;
using ThabeSoft.Lifecycles.StateMachines;
using ThabeSoft.Protocols;
using ThabeSoft.Transports;
using ThabeSoft.Triggers;

namespace ThabeSoft.EdgeGateway.Options;


internal sealed class GatewayOptionsMapper(
        IServiceProvider serviceProvider,
        IConfigurationMapper<LifecycleStateMachineDescriptor> lifecycleStateMachineMapper,
        IConfigurationMapper<LifecycleBatchExecutorDescriptor> lifecycleBatchExecutorMachineMapper,
        IEnumerable<IConfigurationMapper<TransportDescriptor>> transportMappers,
        IEnumerable<IConfigurationMapper<ProtocolDescriptor>> protocolMappers,
        IEnumerable<IConfigurationMapper<TriggerDescriptor>> triggerMappers,
        IEnumerable<IConfigurationMapper<ProtocolAddress>> protocolAddressMappers
    ) : IConfigurationMapper<GatewayOptions>
{
    public bool CanMap(IConfiguration configuration)
    {
        return true;
    }
    public GatewayOptions Map(IConfiguration configuration)
    {
        return new()
        {
            Descriptor = new()
            {
                StateMachine = lifecycleStateMachineMapper.Map(configuration),
                PortBatchExecutor = lifecycleBatchExecutorMachineMapper.Map(configuration),
            },
            Ports = [.. configuration.GetSection("Ports").GetChildren().Select(GetPortConfig)]
        };
    }

    private PortOptions GetPortConfig(IConfigurationSection section)
    {
        return new()
        {
            Name = section.GetSection("Name").Value ?? "未命名端口",
            Descriptor = new()
            {
                Id = PortId.From(section.GetSection("Id").Value.Required("缺少端口Id")),
                Transport = MapFromCollection(transportMappers, section.GetSection("Transport").Required("缺少传输配置"))
            },
            Devices = [.. section.GetSection("Devices").GetChildren().Select(GetDeviceConfig)]
        };
    }

    private DeviceOptions GetDeviceConfig(IConfigurationSection section)
    {
        return new()
        {
            Name = section.GetSection("Name").Value ?? "未命名设备",
            Descriptor = new()
            {
                Id = DeviceId.From(section.GetSection("Id").Value.Required("缺少设备Id")),
                Protocol = MapFromCollection(protocolMappers, section.GetSection("Protocol").Required("缺少协议配置"))
            },
            Subscriptions = [.. section.GetSection("Subscriptions").GetChildren().Select(GetSubscriptionConfig)]
        };
    }

    private SubscriptionOptions GetSubscriptionConfig(IConfigurationSection section)
    {
        var dataType = section.GetSection("Codec:DataType").Value.Required($"缺少数据类型: {section.Path}")
             .ToEnum<DataType>();

        return new()
        {
            Name = section.GetSection("Name").Value ?? "未命名订阅",
            Descriptor = dataType switch
            {
                DataType.Bits => GetGenericDescriptor<BitArray>(),
                DataType.Bool => GetGenericDescriptor<bool>(),
                DataType.Byte => GetGenericDescriptor<byte>(),

                DataType.UInt16 => GetGenericDescriptor<ushort>(),
                DataType.Int16 => GetGenericDescriptor<short>(),
                DataType.Char => GetGenericDescriptor<char>(),

                DataType.UInt32 => GetGenericDescriptor<uint>(),
                DataType.Int32 => GetGenericDescriptor<int>(),
                DataType.Float => GetGenericDescriptor<float>(),

                DataType.UInt64 => GetGenericDescriptor<ulong>(),
                DataType.Int64 => GetGenericDescriptor<long>(),
                DataType.Double => GetGenericDescriptor<double>(),

                _ => throw new InvalidOperationException("不支持的数据类型")
            }
        };


        SubscriptionDescriptor<T> GetGenericDescriptor<T>() where T : notnull
        {
            return new()
            {
                Id = SubscriptionId.From(section.GetSection("Id").Value.Required("缺少订阅Id")),
                Trigger = MapFromCollection(triggerMappers, section.GetSection("Trigger").Required("缺少触发器")),
                Tag = new
                (
                    address: MapFromCollection(protocolAddressMappers, section.GetSection("DataAddress").Required("缺少数据地址")),
                    codec: GetCodecDescriptor<T>(section)
                )
            };
        }

        CodecDescriptor<T> GetCodecDescriptor<T>(IConfigurationSection section) where T : notnull
        {
            var codecs = serviceProvider.GetServices<IConfigurationMapper<CodecDescriptor<T>>>();
            return MapFromCollection(codecs, section.GetSection("Codec").Required("缺少数据编码器"));
        }
    }


    private static T MapFromCollection<T>(IEnumerable<IConfigurationMapper<T>> mappers, IConfigurationSection section)
    {
        var mapper = mappers.LastOrDefault(x => x.CanMap(section))
            ?? throw new InvalidOperationException($"节点  ({section.Path}) 无法映射, 没有可执行的映射器");

        return mapper.Map(section);
    }
}
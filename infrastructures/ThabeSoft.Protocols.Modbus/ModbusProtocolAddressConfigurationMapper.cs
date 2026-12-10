using Microsoft.Extensions.Configuration;
using System.Xml.Linq;
using ThabeSoft.Codecs;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Guard;
using ThabeSoft.Sizing;

namespace ThabeSoft.Protocols.Modbus;


internal sealed class ModbusProtocolAddressConfigurationMapper(
    IConfiguration configurationRoot,
    IConfigurationMapper<CodecDescriptor> codecMapper
    ) : IConfigurationMapper<ProtocolAddress>
{
    public bool CanMap(IConfiguration selection)
    {
        if (selection is not IConfigurationSection node) return false;

        var subscriptionPath = ConfigurationPath.GetParentPath(node.Path);
        var subscriptionCollectionPath = ConfigurationPath.GetParentPath(subscriptionPath);
        var deviceCollectionPath = ConfigurationPath.GetParentPath(subscriptionCollectionPath);

        var type = configurationRoot.GetSection($"{deviceCollectionPath}:Protocol:Type").Value?
            .ToEnum<ProtocolType>();

        return type == ProtocolType.Modbus;
    }

    public ProtocolAddress Map(IConfiguration selection)
    {
        var node = selection.AssertType<IConfigurationSection>("配置节点类型错误");
        var subscriptionPath = ConfigurationPath.GetParentPath(node.Path);
        var codecDescriptor = codecMapper.Map(configurationRoot.GetSection($"{subscriptionPath}:Codec"));
        var codecBitSized = codecDescriptor.AssertType<IBitSized>();


        var kind = selection.GetSection("Kind").Value
            .Required("缺少数据区域类型")
            .ToEnum<ModbusDataKind>();

        var slaveId = selection.GetSection("SlaveId").Value
            .Required("缺少从站Id")
            .ToByte();

        var address = selection.GetSection("Address").Value
            .Required("缺少数据起始地址")
            .ToUInt16();


        var quantity = GetQuantity(kind, codecBitSized);


        return kind switch
        {
            ModbusDataKind.Coil => ModbusProtocolAddress.Coil(slaveId, address, quantity),
            ModbusDataKind.DiscreteInput => ModbusProtocolAddress.DiscreteInput(slaveId, address, quantity),
            ModbusDataKind.HoldingRegister => ModbusProtocolAddress.HoldingRegister(slaveId, address, quantity),
            ModbusDataKind.InputRegister => ModbusProtocolAddress.InputRegister(slaveId, address, quantity),
            _ => throw new InvalidOperationException($"无法处理的数据区域: {kind}")
        };
    }

    private static ushort GetQuantity(ModbusDataKind kind, IBitSized bitSized)
    {
        return kind switch
        {
            ModbusDataKind.Coil or ModbusDataKind.DiscreteInput => (ushort)bitSized.RequiredBits,
            ModbusDataKind.HoldingRegister or ModbusDataKind.InputRegister => (ushort)bitSized.GetCeilingWordCount(),
            _ => throw new InvalidOperationException($"无法处理的数据区域: {kind}")
        };
    }
}
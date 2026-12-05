using ThabeSoft.Configuration.Mapping;
using Microsoft.Extensions.Configuration;

namespace ThabeSoft.Protocols.Modbus;


internal sealed class ModbusProtocolDescriptorConfigurationMapper : IConfigurationMapper<ProtocolDescriptor>
{
    public bool CanMap(IConfiguration selection)
    {
        if (!Enum.TryParse<ProtocolType>(selection.GetSection("Type").Value, true, out var enumValue))
            return false;

        return enumValue == ProtocolType.Modbus;
    }

    public ProtocolDescriptor Map(IConfiguration selection)
    {
        var frameFormat = selection.GetSection("FrameFormat").Value;

        if (!Enum.TryParse<ModbusFrameFormat>(frameFormat, true, out var format))
            throw new InvalidOperationException("无效的帧类型");

        return ModbusProtocolDescriptor.Create(format);
    }
}
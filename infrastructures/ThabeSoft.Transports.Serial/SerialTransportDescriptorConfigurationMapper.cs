using Microsoft.Extensions.Configuration;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Transports.Serial;


internal sealed class SerialTransportDescriptorConfigurationMapper(
        IConfigurationMapper<RetryDescriptor> retryDescriptorMapper
    ) : IConfigurationMapper<TransportDescriptor>
{
    public bool CanMap(IConfiguration root)
    {
        if (!Enum.TryParse<TransportType>(root.GetSection("Type").Value, true, out var enumValue))
            return false;

        return enumValue == TransportType.Serial;
    }

    public TransportDescriptor Map(IConfiguration root)
    {
        var type = root.GetSection("Type").Value
            .Required("缺少类型")
            .ToEnum<TransportType>();

        if (type != TransportType.Serial)
            throw new InvalidOperationException($"传输配置中出现不支持的传输协议类型: {type}");


        var portName = root.GetSection("PortName").Value
            .Required("缺少串口名称")
            .PortName();

        var baudRate = root.GetSection("BaudRate").Value
            .Required("缺少波特率")
            .ToInt32()
            .StandardBaudRate();

        var dataBits = root.GetSection("DataBits").Value
            .Required("缺少数据位")
            .ToInt32()
            .DataBits();

        var parity = root.GetSection("Parity").Value
            .Required("缺少校验值")
            .ToEnum<SerialParity>();

        var stopBits = root.GetSection("StopBits").Value
            .Required("缺少停止位")
            .ToEnum<SerialStopBits>();

        var retry = retryDescriptorMapper.Map(root.GetSection("Retry").Required("缺少重试信息"));

        return new SerialTransportDescriptor()
        {
            PortName = portName,
            BaudRate = baudRate,
            DataBits = dataBits,
            Parity = parity,
            StopBits = stopBits,
            Retry = retry
        };
    }
}
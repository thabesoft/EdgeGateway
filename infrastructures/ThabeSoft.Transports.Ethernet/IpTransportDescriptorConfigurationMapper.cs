using Microsoft.Extensions.Configuration;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Transports.Ethernet;


internal sealed class IpTransportDescriptorConfigurationMapper(
        IConfigurationMapper<RetryDescriptor> retryDescriptorMapper
    ) : IConfigurationMapper<TransportDescriptor>
{
    public bool CanMap(IConfiguration root)
    {
        if (!Enum.TryParse<TransportType>(root.GetSection("Type")?.Value, true, out var enumValue))
            return false;

        return enumValue == TransportType.Ethernet;
    }

    public TransportDescriptor Map(IConfiguration root)
    {
        var type = root.GetSection("Type").Value
            .Required("缺少传输类型")
            .ToEnum<TransportType>();

        if (type != TransportType.Ethernet)
            throw new InvalidOperationException("不支持");

        var ip = root.GetSection("Ip").Value
            .Required("缺少Ip")
            .ToIpAddress();

        var port = root.GetSection("Port").Value
            .Required("缺少端口")
            .ToInt32();

        var ipProtocolType = root.GetSection("ProtocolType").Value
            .Required("缺少Ip协议类型")
            .ToEnum<IpProtocolType>();

        return new IpTransportDescriptor()
        {
            IP = ip,
            Port = port,
            ProtocolType = ipProtocolType,
            Retry = MapRetryOrDefault(root)
        };
    }

    private RetryDescriptor MapRetryOrDefault(IConfiguration selection)
    {
        var retryNode = selection.GetSection("Retry");
        if (retryNode is null) return Retry.Default;

        return retryDescriptorMapper.Map(retryNode);
    }
}
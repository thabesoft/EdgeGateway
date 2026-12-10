using Microsoft.Extensions.Logging;
using ThabeSoft.EdgeGateway.Devices;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Guard;
using ThabeSoft.Protocols;

namespace ThabeSoft.EdgeGateway.Readings;


internal sealed class SqliteReadingSink(ILogger<SqliteReadingSink> logger) : IReadingSink
{
    public async ValueTask WriteAsync<T>(ReadingContext context, Reading<T> reading, CancellationToken cancellationToken = default) where T : notnull
    {
        var datapoint = new DataPoint()
        {
            PortId = context.PortId,
            DeviceId = context.DeviceId,
            DataAddress = context.DataAddress,
            Timestamp = reading.Timestamp,
            Quality = reading.Quality,
            Value = reading.Value
        };

        logger.LogInformation("数据点储存({Value})", datapoint);
    }


    private readonly record struct DataPoint
    {
        public required PortId PortId { get; init => field = value.Required(); }
        public required DeviceId DeviceId { get; init => field = value.Required(); }
        public required ProtocolAddress DataAddress { get; init => field = value.Required(); }
        public required DateTimeOffset Timestamp { get; init => field = value.NotDefault("时间戳异常"); }
        public required ReadingQuality Quality { get; init => field = value.Defined("不支持的质量类型"); }
        public required object Value { get; init => field = value.Required("值不可为空"); }
    }
}
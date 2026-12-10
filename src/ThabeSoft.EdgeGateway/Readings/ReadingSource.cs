using ThabeSoft.Protocols.Accessor;

namespace ThabeSoft.EdgeGateway.Readings;


internal sealed class ReadingSource<T>(
    DataAccessDescriptor<T> tagDescriptor,
    IProtocolAccessor protocolAccessor
    ) where T : notnull
{
    public Reading<T>? Latest { get; private set; }


    public async ValueTask<Reading<T>> ReadAsync(CancellationToken cancellationToken)
    {
        var value = await protocolAccessor.ReadAsync(tagDescriptor, cancellationToken);

        var reading = Reading.Good(value);
        Latest = reading;

        return reading;
    }
}
using ThabeSoft.Primitives;
using ThabeSoft.Primitives.Guard;
using ThabeSoft.Protocols.Accessor;

namespace ThabeSoft.EdgeGateway.Options;


public sealed class TagOptions
{
    public required IDataAccessDescriptor Descriptor { get; set => field = value.Required(); }
    public required DataType Kind { get; set => field = value.Required(); }
}
using System.Collections;
using ThabeSoft.Guard;
using ThabeSoft.Sizing;

namespace ThabeSoft.Codecs.Bits;


public sealed record class BitsCodecDescriptor : CodecDescriptor<BitArray>, IBitSized
{
    public required BitOrder BitOrder { get; init => field = value.Defined(); }
    public required int RequiredBits { get; init => field = value.Positive(); }
}
using ThabeSoft.Guard;
using ThabeSoft.Sizing;

namespace ThabeSoft.Codecs.Bytes;


public sealed record class BoolCodecDescriptor : CodecDescriptor<bool>, IBitSized
{
    public int BitOffset { get; init => field = value.InRange(0, 7); }
    public int RequiredBits { get; } = BinarySizes.BoolBitsLength;
}
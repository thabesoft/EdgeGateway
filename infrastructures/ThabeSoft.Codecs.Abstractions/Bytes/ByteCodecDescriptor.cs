using ThabeSoft.Sizing;

namespace ThabeSoft.Codecs.Bytes;


public sealed record class ByteCodecDescriptor : CodecDescriptor<byte>, IBitSized
{
    private ByteCodecDescriptor() { }
    public static ByteCodecDescriptor Instance { get; } = new();

    public int RequiredBits { get; } = BinarySizes.ByteLength;
}
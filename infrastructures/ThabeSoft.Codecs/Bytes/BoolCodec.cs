using ThabeSoft.Sizing;

namespace ThabeSoft.Codecs.Bytes;


public sealed class BoolCodec : ICodec<bool>, IBitSized
{
    private static readonly ICodec<bool>[] _cache = CreateCache();

    private static ICodec<bool>[] CreateCache()
    {
        var cache = new ICodec<bool>[8];
        for (var i = 0; i < cache.Length; i++)
            cache[i] = new BoolCodec(i);
        return cache;
    }

    public static ICodec<bool> BitOffset(int bitOffset)
    {
        const int minOffset = 0;
        const int maxOffset = BinarySizes.BoolBitsLength - 1;

        if (bitOffset is < minOffset or > maxOffset)
            throw new ArgumentOutOfRangeException(nameof(bitOffset), bitOffset, $"位偏移必须在 {maxOffset}~{maxOffset}");

        return _cache[bitOffset];
    }


    private readonly int _bitOffset;
    private BoolCodec(int bitOffset) => _bitOffset = bitOffset;


    public const int RequiredBytes = BinarySizes.BoolByteLength;
    public int RequiredBits { get; } = BinarySizes.BoolBitsLength;


    public int Encode(bool value, Span<byte> buffer)
    {
        if (buffer.Length < RequiredBytes)
            throw new ArgumentException($"缓冲区至少需要 {RequiredBytes} 字节。", nameof(buffer));

        var mask = (byte)(1 << _bitOffset);
        if (value)
            buffer[0] |= mask;    // 置位
        else
            buffer[0] &= (byte)~mask;   // 清位

        return RequiredBytes;
    }

    public bool Decode(ReadOnlySpan<byte> raw)
    {
        if (raw.Length < RequiredBytes)
            throw new ArgumentException($"数据至少需要 {RequiredBytes} 字节。", nameof(raw));

        return (raw[0] & (1 << _bitOffset)) != 0;
    }
}
namespace ThabeSoft.Codecs;


public static class BinarySizes
{
    public const int BitsPerByte = 8;


    public const int ByteLength = 1;
    public const int ByteBitsLength = ByteLength * BitsPerByte;

    public const int BoolByteLength = 1;
    public const int BoolBitsLength = BoolByteLength * BitsPerByte;


    public const int WordByteLength = 2;
    public readonly static int WordBitsLength = WordByteLength * BitsPerByte;


    public const int DWordByteLength = 4;
    public readonly static int DWordBitsLength = DWordByteLength * BitsPerByte;


    public const int QWordByteLength = 8;
    public readonly static int QWordBitsLength = QWordByteLength * BitsPerByte;
}
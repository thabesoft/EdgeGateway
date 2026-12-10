namespace ThabeSoft.Sizing;


public interface IBitSized
{
    int RequiredBits { get; }
}

public static class BitSizedExtensions
{
    extension(IBitSized bitSized)
    {

        /// <summary>
        /// 向上取整, 转为对应的字节数
        /// </summary>
        public int GetCeilingByteCount()
        {
            if (bitSized.RequiredBits <= 0) return 0;
            return (bitSized.RequiredBits + 7) / 8;
        }

        /// <summary>
        /// 向上取整, 转为对应的字数
        /// </summary>
        public int GetCeilingWordCount()
        {
            if (bitSized.RequiredBits <= 0) return 0;
            return (bitSized.RequiredBits + 15) / 16;
        }
    }
}
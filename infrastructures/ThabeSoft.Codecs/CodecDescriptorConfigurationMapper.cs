using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections;
using System.Runtime.CompilerServices;
using ThabeSoft.Codecs.Bits;
using ThabeSoft.Codecs.DWords;
using ThabeSoft.Codecs.QWords;
using ThabeSoft.Codecs.Words;
using ThabeSoft.Configuration.Mapping;
using ThabeSoft.Primitives;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Codecs;


internal sealed class CodecDescriptorConfigurationMapper(
        IServiceProvider serviceProvider,
        ILogger<CodecDescriptorConfigurationMapper> logger
    ) :
    IConfigurationMapper<CodecDescriptor>,
    IConfigurationMapper<CodecDescriptor<ushort>>, IConfigurationMapper<CodecDescriptor<short>>, IConfigurationMapper<CodecDescriptor<char>>,
    IConfigurationMapper<CodecDescriptor<uint>>, IConfigurationMapper<CodecDescriptor<int>>, IConfigurationMapper<CodecDescriptor<float>>,
    IConfigurationMapper<CodecDescriptor<ulong>>, IConfigurationMapper<CodecDescriptor<long>>, IConfigurationMapper<CodecDescriptor<double>>,
    IConfigurationMapper<CodecDescriptor<bool>>, IConfigurationMapper<CodecDescriptor<byte>>, IConfigurationMapper<CodecDescriptor<BitArray>>
{
    public bool CanMap(IConfiguration root)
    {
        if (!Enum.TryParse<DataType>(root.GetSection("DataType").Value, true, out var enumValue))
            return false;

        return Enum.IsDefined(enumValue);
    }
    public CodecDescriptor Map(IConfiguration configuration)
    {
        var type = configuration.GetSection("DataType").Value.Required("缺少数据类型")
            .ToEnum<DataType>();

        return type switch
        {
            DataType.Byte => GetMapper<byte>(),
            DataType.Bool => GetMapper<bool>(),
            DataType.UInt16 => GetMapper<ushort>(),
            DataType.Int16 => GetMapper<short>(),
            DataType.Char => GetMapper<char>(),
            DataType.UInt32 => GetMapper<uint>(),
            DataType.Int32 => GetMapper<int>(),
            DataType.Float => GetMapper<float>(),
            DataType.UInt64 => GetMapper<ulong>(),
            DataType.Int64 => GetMapper<long>(),
            DataType.Double => GetMapper<double>(),
            DataType.Bits => GetMapper<BitArray>(),
            _ => throw new InvalidOperationException($"无法处理的数据类型: {type}")
        };

        CodecDescriptor GetMapper<T>() where T : notnull
        {
            var mapper = serviceProvider.GetRequiredService<IConfigurationMapper<CodecDescriptor<T>>>();
            return mapper.Map(configuration);
        }
    }



    CodecDescriptor<byte> IConfigurationMapper<CodecDescriptor<byte>>.Map(IConfiguration root) =>
        Codec.Byte;
    CodecDescriptor<bool> IConfigurationMapper<CodecDescriptor<bool>>.Map(IConfiguration root) =>
       Codec.Bool(GetBoolBitOffset(root));

    CodecDescriptor<ushort> IConfigurationMapper<CodecDescriptor<ushort>>.Map(IConfiguration root) =>
      Codec.UInt16(GetWordEndianess(root));
    CodecDescriptor<short> IConfigurationMapper<CodecDescriptor<short>>.Map(IConfiguration root) =>
       Codec.Int16(GetWordEndianess(root));
    CodecDescriptor<char> IConfigurationMapper<CodecDescriptor<char>>.Map(IConfiguration root) =>
       Codec.Char(GetWordEndianess(root));


    CodecDescriptor<uint> IConfigurationMapper<CodecDescriptor<uint>>.Map(IConfiguration root) =>
       Codec.UInt32(GetDWordEndianess(root));
    CodecDescriptor<int> IConfigurationMapper<CodecDescriptor<int>>.Map(IConfiguration root) =>
       Codec.Int32(GetDWordEndianess(root));
    CodecDescriptor<float> IConfigurationMapper<CodecDescriptor<float>>.Map(IConfiguration root) =>
       Codec.Float(GetDWordEndianess(root));


    CodecDescriptor<ulong> IConfigurationMapper<CodecDescriptor<ulong>>.Map(IConfiguration root) =>
      Codec.UInt64(GetQWordEndianess(root));
    CodecDescriptor<long> IConfigurationMapper<CodecDescriptor<long>>.Map(IConfiguration root) =>
       Codec.Int64(GetQWordEndianess(root));
    CodecDescriptor<double> IConfigurationMapper<CodecDescriptor<double>>.Map(IConfiguration root) =>
       Codec.Double(GetQWordEndianess(root));


    CodecDescriptor<BitArray> IConfigurationMapper<CodecDescriptor<BitArray>>.Map(IConfiguration root) =>
       Codec.Bits(GetBitCount(root), GetBitOrder(root));



    private static int GetBoolBitOffset(IConfiguration node)
    {
        return node.GetSection("BitOffset").Value
            .Required("缺少位偏移")
            .ToInt32();
    }
    private static BitOrder GetBitOrder(IConfiguration node)
    {
        return node.GetSection("BitOrder").Value
            .Required("缺少位序")
            .ToEnum<BitOrder>();
    }
    private static int GetBitCount(IConfiguration node)
    {
        return node.GetSection("BitCount").Value
            .Required("缺少位数")
            .ToInt32();
    }


    private static WordEndianess GetWordEndianess(IConfiguration node)
    {
        return node.GetSection("Endianess").Value
            .Required("缺少字节序")
            .ToEnum<WordEndianess>();
    }
    private static DWordLayout GetDWordEndianess(IConfiguration node)
    {
        return node.GetSection("Layout").Value
            .Required("缺少字节布局")
            .ToEnum<DWordLayout>();
    }
    private IEnumerable<QWordSwap> GetQWordEndianess(IConfiguration node)
    {
        foreach (var i in node.GetSection("Swaps").GetChildren())
        {
            var str = i.Value.Required("缺少 QWordSwap 值");
            if (string.IsNullOrWhiteSpace(str)) continue;

            if (Enum.TryParse<QWordSwap>(str, ignoreCase: true, out var swap))
            {
                yield return swap;
            }
            else
            {
                logger.LogWarning("无效的 QWordSwap 值: {Value}", str);
            }
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Collections;
using ThabeSoft.Codecs.Bits;
using ThabeSoft.Codecs.Bytes;
using ThabeSoft.Codecs.DWords;
using ThabeSoft.Codecs.QWords;
using ThabeSoft.Codecs.Words;
using ThabeSoft.Configuration.Mapping;

namespace ThabeSoft.Codecs.DependencyInjection;


public static class DependencyInjectionExtensions
{
    extension(IServiceCollection descriptors)
    {
        /// <summary>
        /// 添加编码器模块
        /// </summary>
        public IServiceCollection AddCodecs()
        {
            descriptors.AddCodecResolver();
            descriptors.AddCodecsConfigMapper();
            return descriptors;
        }

        /// <summary>
        /// 添加编码能力
        /// </summary>
        internal void AddCodecResolver()
        {
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecFactory, CodecFactory>());

            // Byte
            descriptors.AddSingleton<ICodecResolver<bool>, BoolCodecResolver>();
            descriptors.AddSingleton<ICodecResolver<byte>, ByteCodecResolver>();

            // Word
            descriptors.AddSingleton<ICodecResolver<ushort>, UInt16CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<short>, Int16CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<char>, CharCodecResolver>();
            // DWord
            descriptors.AddSingleton<ICodecResolver<uint>, UInt32CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<int>, Int32CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<float>, FloatCodecResolver>();

            // Qword
            descriptors.AddSingleton<ICodecResolver<ulong>, UInt64CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<long>, Int64CodecResolver>();
            descriptors.AddSingleton<ICodecResolver<double>, DoubleCodecResolver>();

            // Bits
            descriptors.AddSingleton<ICodecResolver<BitArray>, BitsCodecResolver>();
        }

        /// <summary>
        /// 添加编码配置解析能力
        /// </summary>
        internal void AddCodecsConfigMapper()
        {
            descriptors.TryAddSingleton<CodecDescriptorConfigurationMapper>();
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());

            // byte
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<bool>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<byte>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());

            // word
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<ushort>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<short>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<char>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());

            // dword
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<int>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<uint>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<float>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());

            // qword
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<double>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<ulong>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<long>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());

            // bits
            descriptors.TryAddSingleton<IConfigurationMapper<CodecDescriptor<BitArray>>>(sp => sp.GetRequiredService<CodecDescriptorConfigurationMapper>());
        }
    }
}
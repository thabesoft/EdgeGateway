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
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<bool>, BoolCodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<byte>, ByteCodecResolver>());

            // Word
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<ushort>, UInt16CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<short>, Int16CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<char>, CharCodecResolver>());

            // DWord
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<uint>, UInt32CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<int>, Int32CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<float>, FloatCodecResolver>());

            // Qword
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<ulong>, UInt64CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<long>, Int64CodecResolver>());
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<double>, DoubleCodecResolver>());

            // Bits
            descriptors.TryAddEnumerable(ServiceDescriptor.Singleton<ICodecResolver<BitArray>, BitsCodecResolver>());
        }

        /// <summary>
        /// 添加编码配置解析能力
        /// </summary>
        internal void AddCodecsConfigMapper()
        {
            descriptors.TryAddSingleton<CodecDescriptorConfigMapper>();

            // byte
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<bool>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<byte>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());

            // word
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<ushort>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<short>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<char>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());

            // dword
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<int>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<uint>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<float>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());

            // qword
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<double>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<ulong>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<long>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());

            // bits
            descriptors.TryAddSingleton<IConfigMapper<CodecDescriptor<BitArray>>>(sp => sp.GetRequiredService<CodecDescriptorConfigMapper>());
        }
    }
}
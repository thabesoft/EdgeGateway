using System.Collections;
using ThabeSoft.Codecs;
using ThabeSoft.Guard;
using ThabeSoft.Protocols.Accessor;
using ThabeSoft.Sizing;

namespace ThabeSoft.Protocols.Modbus;


public static class Modbus
{
    #region --协议--

    public static ModbusProtocolDescriptor Rtu => ModbusProtocolDescriptor.Rtu;
    public static ModbusProtocolDescriptor Ascii => ModbusProtocolDescriptor.Ascii;
    public static ModbusProtocolDescriptor Ip = ModbusProtocolDescriptor.Ip;

    #endregion

    #region --标签--

    public static DataAccessDescriptor<bool> Coil(byte slaveId, ushort address, int bitOffset = 0)
    {
        var protocolAddress = ModbusProtocolAddress.Coil(slaveId, address, 8);
        var codec = Codec.Bool(bitOffset);

        return DataAccessDescriptor.Create(protocolAddress, codec);
    }
    public static DataAccessDescriptor<bool> DiscreteInput(byte slaveId, ushort address, int bitOffset = 0)
    {
        var protocolAddress = ModbusProtocolAddress.DiscreteInput(slaveId, address, 8);
        var codec = Codec.Bool(bitOffset);

        return DataAccessDescriptor.Create(protocolAddress, codec);
    }

    public static DataAccessDescriptor<BitArray> Coils(byte slaveId, ushort address, ushort quantity)
    {
        var protocolAddress = ModbusProtocolAddress.Coil(slaveId, address, quantity);
        var codec = Codec.BitsLsbFirst(quantity);

        return DataAccessDescriptor.Create(protocolAddress, codec);
    }
    public static DataAccessDescriptor<BitArray> DiscreteInputs(byte slaveId, ushort address, ushort quantity)
    {
        var protocolAddress = ModbusProtocolAddress.DiscreteInput(slaveId, address, quantity);
        var codec = Codec.BitsLsbFirst(quantity);

        return DataAccessDescriptor.Create(protocolAddress, codec);
    }


    public static DataAccessDescriptor<T> HoldingRegister<T>(byte slaveId, ushort address, CodecDescriptor<T> codec) where T : unmanaged
    {
        codec = codec.Required("编码器不可为空");
        var codecBits = codec.AssertType<IBitSized>();

        // 位数必须能被 16 整除（整数个 word）
        if (codecBits.RequiredBits <= 0 || codecBits.RequiredBits % 16 != 0)
            throw new InvalidOperationException("编码器位数必须是 16 的正整数倍");

        var wordCount = codecBits.GetCeilingWordCount();
        if (wordCount > ushort.MaxValue)
            throw new ArgumentOutOfRangeException("寄存器数量超过上限");


        var dataAddress = ModbusProtocolAddress.HoldingRegister(slaveId, address, (ushort)wordCount);
        return DataAccessDescriptor.Create(dataAddress, codec);
    }

    public static DataAccessDescriptor<T> InputRegister<T>(byte slaveId, ushort address, CodecDescriptor<T> codec) where T : unmanaged
    {
        codec = codec.Required("编码器不可为空");
        var codecBits = codec.AssertType<IBitSized>();

        // 位数必须能被 16 整除（整数个 word）
        if (codecBits.RequiredBits <= 0 || codecBits.RequiredBits % 16 != 0)
            throw new InvalidOperationException("编码器位数必须是 16 的正整数倍");

        var wordCount = codecBits.GetCeilingWordCount();
        if (wordCount > ushort.MaxValue)
            throw new ArgumentOutOfRangeException("寄存器数量超过上限");


        var dataAddress = ModbusProtocolAddress.InputRegister(slaveId, address, (ushort)wordCount);
        return DataAccessDescriptor.Create(dataAddress, codec);
    }

    #endregion
}
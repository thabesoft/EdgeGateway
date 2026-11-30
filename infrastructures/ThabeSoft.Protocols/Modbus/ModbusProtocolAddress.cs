using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ThabeSoft.Codecs;
using ThabeSoft.Primitives.Guard;

namespace ThabeSoft.Protocols.Modbus;


public sealed record class ModbusProtocolAddress : ProtocolAddress, IBitSized
{
    private ModbusProtocolAddress() { }
    // Coil(0, 1)
    public override string ToString() => $"{Kind}({StartAddress}, {Quantity})";


    public override ProtocolType ProtocolType => ProtocolType.Modbus;
    public required byte SlaveId { get; init; }
    public required ModbusDataKind Kind { get; init => field = value.Defined(); }
    public required ushort StartAddress { get; init; }
    public required ushort Quantity { get; init; }
    public required int RequiredBits { get; init; }



    /// <summary>
    /// 线圈
    /// </summary>
    /// <param name="slaveId">从站Id</param>
    /// <param name="address">起始地址</param>
    /// <param name="quantity">线圈数量</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static ModbusProtocolAddress Coil(byte slaveId, ushort address, ushort quantity)
    {
        if (quantity == 0)
            ThrowInvalidQuantity(quantity);
        if ((uint)address + quantity > 65536)
            ThrowAddressOutOfRange(address, quantity);


        return new()
        {
            SlaveId = slaveId,
            Kind = ModbusDataKind.Coil,
            StartAddress = address,
            Quantity = quantity,
            RequiredBits = quantity
        };
    }

    /// <summary>
    /// 离散输入
    /// </summary>
    /// <param name="slaveId">从站Id</param>
    /// <param name="address">起始地址</param>
    /// <param name="quantity">线圈数量</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static ModbusProtocolAddress DiscreteInput(byte slaveId, ushort address, ushort quantity)
    {
        if (quantity == 0)
            ThrowInvalidQuantity(quantity);
        if ((uint)address + quantity > 65536)
            ThrowAddressOutOfRange(address, quantity);

        return new()
        {
            SlaveId = slaveId,
            Kind = ModbusDataKind.DiscreteInput,
            StartAddress = address,
            Quantity = quantity,
            RequiredBits = quantity
        };
    }

    /// <summary>
    /// 保持寄存器
    /// </summary>
    /// <param name="slaveId">从站Id</param>
    /// <param name="address">起始地址</param>
    /// <param name="quantity">寄存器数量</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static ModbusProtocolAddress HoldingRegister(byte slaveId, ushort address, ushort quantity)
    {
        if (quantity == 0)
            ThrowInvalidQuantity(quantity);
        if ((uint)address + quantity > 65536)
            ThrowAddressOutOfRange(address, quantity);

        return new()
        {
            SlaveId = slaveId,
            Kind = ModbusDataKind.HoldingRegister,
            StartAddress = address,
            Quantity = quantity,
            RequiredBits = quantity * 16
        };
    }

    /// <summary>
    /// 输入寄存器
    /// </summary>
    /// <param name="slaveId">从站Id</param>
    /// <param name="address">起始地址</param>
    /// <param name="quantity">寄存器数量</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static ModbusProtocolAddress InputRegister(byte slaveId, ushort address, ushort quantity)
    {
        if (quantity == 0)
            ThrowInvalidQuantity(quantity);
        if ((uint)address + quantity > 65536)
            ThrowAddressOutOfRange(address, quantity);

        return new()
        {
            SlaveId = slaveId,
            Kind = ModbusDataKind.InputRegister,
            StartAddress = address,
            Quantity = quantity,
            RequiredBits = quantity * 16
        };
    }




    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInvalidQuantity(ushort quantity) =>
        throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Modbus 数据长度不能为 0。");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowAddressOutOfRange(ushort address, ushort quantity) =>
        throw new ArgumentOutOfRangeException(nameof(address), $"起始地址 {address} 加上数量 {quantity} 超出了 Modbus 协议的最大寻址空间 (65536)。");
}

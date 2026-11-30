using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ThabeSoft.Protocols.Modbus;


public static class ModbusGuard
{
    extension(ushort quantity)
    {
        /// <summary>
        /// 读线圈(FC01)数量上限2000
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ReadCoilQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 2000;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "读线圈数量必须在 [1, 2000] 之间");
            }

            return quantity;
        }

        /// <summary>
        /// 写线圈(FC0F)数量上限1968
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort WriteCoilQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 1968;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "写线圈数量必须在 [1, 1968] 之间");
            }

            return quantity;
        }


        /// <summary>
        /// 离散输入(FC02)数量上限2000
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort DiscreteInputQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 2000;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "离散输入数量必须在 [1, 2000] 之间");
            }

            return quantity;
        }


        /// <summary>
        /// 读保持寄存器(FC03)数量上限125
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ReadHoldingRegisterQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 125;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "读保持寄存器数量必须在 [1, 125] 之间");
            }

            return quantity;
        }

        /// <summary>
        /// 写保持寄存器(FC03)数据上限123
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort WriteHoldingRegisterQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 123;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "写保持寄存器数量必须在 [1, 123] 之间");
            }

            return quantity;
        }


        /// <summary>
        /// 输入寄存器(FC04)数据上限125
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETCOREAPP
        [StackTraceHidden]
#endif
        [DebuggerHidden]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort InputRegisterQuantity()
        {
            const int MinQuantity = 1;
            const int MaxQuantity = 125;

            if (quantity < MinQuantity || quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    quantity,
                    "输入寄存器数量必须在 [1, 125] 之间");
            }

            return quantity;
        }
    }
}
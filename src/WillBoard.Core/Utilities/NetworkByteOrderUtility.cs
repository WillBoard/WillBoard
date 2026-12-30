using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace WillBoard.Core.Utilities
{
    // Network Byte Order = Big Endian.
    public static class NetworkByteOrderUtility
    {
        public static void WriteUInt16(Span<byte> bufferByteSpan, UInt16 value)
        {
            BinaryPrimitives.WriteUInt16BigEndian(bufferByteSpan, value);
        }

        public static UInt16 ReadUInt16(Span<byte> bufferByteSpan)
        {
            return BinaryPrimitives.ReadUInt16BigEndian(bufferByteSpan);
        }

        public static void WriteUInt32(Span<byte> bufferByteSpan, UInt32 value)
        {
            BinaryPrimitives.WriteUInt32BigEndian(bufferByteSpan, value);
        }

        public static UInt32 ReadUInt32(Span<byte> bufferByteSpan)
        {
            return BinaryPrimitives.ReadUInt32BigEndian(bufferByteSpan);
        }

        public static void WriteUInt64(Span<byte> bufferByteSpan, UInt64 value)
        {
            BinaryPrimitives.WriteUInt64BigEndian(bufferByteSpan, value);
        }

        public static UInt64 ReadUInt64(Span<byte> bufferByteSpan)
        {
            return BinaryPrimitives.ReadUInt64BigEndian(bufferByteSpan);
        }

        public static void WriteUInt128(Span<byte> bufferByteSpan, UInt128 value)
        {
            BinaryPrimitives.WriteUInt128BigEndian(bufferByteSpan, value);
        }

        public static UInt128 ReadUInt128(Span<byte> bufferByteSpan)
        {
            return BinaryPrimitives.ReadUInt128BigEndian(bufferByteSpan);
        }

        public static void WriteUuid(Span<byte> bufferByteSpan, Guid value)
        {
            Span<byte> guidByteSpan = stackalloc byte[16];
            MemoryMarshal.Write(guidByteSpan, in value);

            if (BitConverter.IsLittleEndian == true)
            {
                bufferByteSpan[0] = guidByteSpan[3];
                bufferByteSpan[1] = guidByteSpan[2];
                bufferByteSpan[2] = guidByteSpan[1];
                bufferByteSpan[3] = guidByteSpan[0];

                bufferByteSpan[4] = guidByteSpan[5];
                bufferByteSpan[5] = guidByteSpan[4];

                bufferByteSpan[6] = guidByteSpan[7];
                bufferByteSpan[7] = guidByteSpan[6];
            }
            else
            {
                bufferByteSpan[0] = guidByteSpan[0];
                bufferByteSpan[1] = guidByteSpan[1];
                bufferByteSpan[2] = guidByteSpan[2];
                bufferByteSpan[3] = guidByteSpan[3];

                bufferByteSpan[4] = guidByteSpan[4];
                bufferByteSpan[5] = guidByteSpan[5];

                bufferByteSpan[6] = guidByteSpan[6];
                bufferByteSpan[7] = guidByteSpan[7];
            }

            bufferByteSpan[8] = guidByteSpan[8];
            bufferByteSpan[9] = guidByteSpan[9];
            bufferByteSpan[10] = guidByteSpan[10];
            bufferByteSpan[11] = guidByteSpan[11];
            bufferByteSpan[12] = guidByteSpan[12];
            bufferByteSpan[13] = guidByteSpan[13];
            bufferByteSpan[14] = guidByteSpan[14];
            bufferByteSpan[15] = guidByteSpan[15];
        }

        public static Guid ReadUuid(Span<byte> bufferByteSpan)
        {
            uint a = ReadUInt32(bufferByteSpan.Slice(0, 4));
            ushort b = ReadUInt16(bufferByteSpan.Slice(4, 2));
            ushort c = ReadUInt16(bufferByteSpan.Slice(6, 2));

            var guid = new Guid(
                    a,
                    b,
                    c,
                    bufferByteSpan[8],
                    bufferByteSpan[9],
                    bufferByteSpan[10],
                    bufferByteSpan[11],
                    bufferByteSpan[12],
                    bufferByteSpan[13],
                    bufferByteSpan[14],
                    bufferByteSpan[15]
                );

            return guid;
        }
    }
}

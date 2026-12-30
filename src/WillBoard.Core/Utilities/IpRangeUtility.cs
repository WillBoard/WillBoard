using System;

namespace WillBoard.Core.Utilities
{
    public static class IpRangeUtility
    {
        public static UInt32[] IpVersion4NumberWithCidrToRange(UInt32 ipNumber, byte cidr)
        {
            if (cidr > 32)
            {
                throw new ArgumentOutOfRangeException(nameof(cidr));
            }

            byte maskBits = cidr;
            var mask = UInt32.MaxValue;

            if (maskBits == 0)
            {
                mask = 0;
            }
            else
            {
                mask <<= (32 - maskBits);
            }

            UInt32 ipNumberStart = ipNumber & mask;
            UInt32 ipNumberEnd = ipNumber | (mask ^ UInt32.MaxValue);

            return new UInt32[] { ipNumberStart, ipNumberEnd };
        }

        public static UInt128[] IpVersion6NumberWithCidrToRange(UInt128 ipNumber, byte cidr)
        {
            if (cidr > 128)
            {
                throw new ArgumentOutOfRangeException(nameof(cidr));
            }

            byte maskBits = cidr;
            var mask = UInt128.MaxValue;

            if (maskBits == 0)
            {
                mask = UInt128.Zero;
            }
            else
            {
                mask <<= (128 - maskBits);
            }

            UInt128 ipNumberStart = ipNumber & mask;
            UInt128 ipNumberEnd = ipNumber | (mask ^ UInt128.MaxValue);

            return new UInt128[] { ipNumberStart, ipNumberEnd };
        }
    }
}

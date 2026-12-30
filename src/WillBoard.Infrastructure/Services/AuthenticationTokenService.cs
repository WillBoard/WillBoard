using System;
using System.Buffers;
using System.Buffers.Text;
using System.Text;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services
{
    public class AuthenticationTokenService : IAuthenticationTokenService
    {
        public string Encode(Guid accountId, Guid guid)
        {
            Span<byte> valueByteSpan = stackalloc byte[32];

            NetworkByteOrderUtility.WriteUuid(valueByteSpan.Slice(0, 16), accountId);
            NetworkByteOrderUtility.WriteUuid(valueByteSpan.Slice(16, 16), guid);

            Span<byte> encodedByteSpan = stackalloc byte[44];
            Base64.EncodeToUtf8(valueByteSpan, encodedByteSpan, out _, out _);

            var encodedString = Encoding.UTF8.GetString(encodedByteSpan);

            return encodedString;
        }

        public void Decode(string encodedString, out Guid accountId, out Guid guid)
        {
            Span<byte> encodedByteSpan = stackalloc byte[44];
            Encoding.UTF8.GetBytes(encodedString, encodedByteSpan);

            Span<byte> valueByteSpan = stackalloc byte[32];
            var status = Base64.DecodeFromUtf8(encodedByteSpan, valueByteSpan, out _, out var bytesWritten);

            if (status != OperationStatus.Done || bytesWritten != valueByteSpan.Length)
            {
                throw new FormatException("Invalid authentication token.");
            }

            accountId = NetworkByteOrderUtility.ReadUuid(valueByteSpan.Slice(0, 16));
            guid = NetworkByteOrderUtility.ReadUuid(valueByteSpan.Slice(16, 16));
        }

        public bool TryDecode(string encodedString, out Guid accountId, out Guid guid)
        {
            try
            {
                Decode(encodedString, out accountId, out guid);
                return true;
            }
            catch
            {
                accountId = default(Guid);
                guid = default(Guid);
                return false;
            }
        }
    }
}

using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.Services
{
    // Based on Identity password hasher (https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs).
    public class PasswordService : IPasswordService
    {
        public string HashPassword(string password)
        {
            RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
            KeyDerivationPrf prf = KeyDerivationPrf.HMACSHA512;
            int iterationCount = 100000;
            int saltSize = 128 / 8;
            int requestedByteCount = 256 / 8;

            byte[] saltByteArray = new byte[saltSize];
            randomNumberGenerator.GetBytes(saltByteArray);
            byte[] subkeyByteArray = KeyDerivation.Pbkdf2(password, saltByteArray, prf, iterationCount, requestedByteCount);

            Span<byte> outputByteSpan = new byte[12 + saltByteArray.Length + subkeyByteArray.Length];
            NetworkByteOrderUtility.WriteUInt32(outputByteSpan.Slice(0, 4), (uint)prf);
            NetworkByteOrderUtility.WriteUInt32(outputByteSpan.Slice(4, 4), (uint)iterationCount);
            NetworkByteOrderUtility.WriteUInt32(outputByteSpan.Slice(8, 4), (uint)saltSize);
            saltByteArray.CopyTo(outputByteSpan.Slice(12, saltByteArray.Length));
            subkeyByteArray.CopyTo(outputByteSpan.Slice(12 + saltSize, subkeyByteArray.Length));
            return Convert.ToBase64String(outputByteSpan);
        }

        public bool VerifyPassword(string hashedPassword, string password)
        {
            try
            {
                Span<byte> decodedHashedPasswordByteSpan = Convert.FromBase64String(hashedPassword);

                KeyDerivationPrf prf = (KeyDerivationPrf)NetworkByteOrderUtility.ReadUInt32(decodedHashedPasswordByteSpan.Slice(0, 4));
                int iterationCount = (int)NetworkByteOrderUtility.ReadUInt32(decodedHashedPasswordByteSpan.Slice(4, 4));
                int saltLength = (int)NetworkByteOrderUtility.ReadUInt32(decodedHashedPasswordByteSpan.Slice(8, 4));

                if (saltLength < 128 / 8)
                {
                    return false;
                }

                byte[] saltByteArray = new byte[saltLength];
                decodedHashedPasswordByteSpan.Slice(12, saltByteArray.Length).CopyTo(saltByteArray);

                int subkeyLength = decodedHashedPasswordByteSpan.Length - 12 - saltByteArray.Length;
                if (subkeyLength < 128 / 8)
                {
                    return false;
                }

                byte[] expectedSubkeyByteArray = new byte[subkeyLength];
                decodedHashedPasswordByteSpan.Slice(12 + saltByteArray.Length, expectedSubkeyByteArray.Length).CopyTo(expectedSubkeyByteArray);

                byte[] actualSubkeyByteArray = KeyDerivation.Pbkdf2(password, saltByteArray, prf, iterationCount, subkeyLength);
                return CryptographicOperations.FixedTimeEquals(actualSubkeyByteArray, expectedSubkeyByteArray);
            }
            catch
            {
                return false;
            }
        }
    }
}

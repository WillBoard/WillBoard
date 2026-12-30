using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using WillBoard.Core.Utilities;
using WillBoard.Infrastructure.Services;
using Xunit;

namespace WillBoard.Infrastructure.UnitTests.Services
{
    public class PasswordServiceTests
    {
        private const string Password = "Password1";

        private readonly PasswordService _passwordService = new PasswordService();

        [Fact]
        public void HashPassword_ReturnsExpectedFormat()
        {
            var hashByteArray = Convert.FromBase64String(_passwordService.HashPassword(Password));

            Assert.Equal(60, hashByteArray.Length);
            Assert.Equal(2u, NetworkByteOrderUtility.ReadUInt32(hashByteArray.AsSpan(0, 4)));
            Assert.Equal(100000u, NetworkByteOrderUtility.ReadUInt32(hashByteArray.AsSpan(4, 4)));
            Assert.Equal(16u, NetworkByteOrderUtility.ReadUInt32(hashByteArray.AsSpan(8, 4)));
        }

        [Fact]
        public void VerifyPassword_HashedPassword_ReturnsTrue()
        {
            var hashedPassword = _passwordService.HashPassword(Password);

            Assert.True(_passwordService.VerifyPassword(hashedPassword, Password));
        }

        [Fact]
        public void VerifyPassword_HashWithPreviousParameters_ReturnsTrue()
        {
            var hashedPassword = "AAAAAQAAJxAAAAAQC9kNGpBSolsb/5d4WmWlJ0xXnmx3k+DwITr2BFWoJNajDoy/GSPQsegWi4y8Cq4P";

            Assert.True(_passwordService.VerifyPassword(hashedPassword, "password"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("password1")]
        [InlineData("Password1 ")]
        public void VerifyPassword_AnotherPassword_ReturnsFalse(string password)
        {
            var hashedPassword = _passwordService.HashPassword(Password);

            Assert.False(_passwordService.VerifyPassword(hashedPassword, password));
        }

        [Theory]
        [InlineData("pässword", "pâssword")]
        [InlineData("пароль", "привет")]
        [InlineData("密码", "口令")]
        [InlineData("🔑", "🔒")]
        public void VerifyPassword_NonAsciiPassword_IsDistinguished(string password, string anotherPassword)
        {
            var hashedPassword = _passwordService.HashPassword(password);

            Assert.True(_passwordService.VerifyPassword(hashedPassword, password));
            Assert.False(_passwordService.VerifyPassword(hashedPassword, anotherPassword));
        }

        [Fact]
        public void HashPassword_SamePassword_UsesAnotherSalt()
        {
            Assert.NotEqual(_passwordService.HashPassword(Password), _passwordService.HashPassword(Password));
        }

        [Theory]
        [InlineData(16, 16, true)]
        [InlineData(16, 32, true)]
        [InlineData(32, 64, true)]
        [InlineData(15, 32, false)]
        [InlineData(16, 15, false)]
        public void VerifyPassword_HashCreatedOutsideOfService_RequiresMinimumSizes(int saltSize, int subkeySize, bool expected)
        {
            var hashedPassword = CreateHashedPassword(saltSize, subkeySize);

            Assert.Equal(expected, _passwordService.VerifyPassword(hashedPassword, Password));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("AAAA")]
        [InlineData("not a base64 value")]
        public void VerifyPassword_InvalidHash_ReturnsFalse(string? hashedPassword)
        {
            Assert.False(_passwordService.VerifyPassword(hashedPassword, Password));
        }

        [Fact]
        public void VerifyPassword_ChangedHash_ReturnsFalse()
        {
            var hashByteArray = Convert.FromBase64String(_passwordService.HashPassword(Password));
            hashByteArray[^1] ^= 1;

            Assert.False(_passwordService.VerifyPassword(Convert.ToBase64String(hashByteArray), Password));
        }

        private static string CreateHashedPassword(int saltSize, int subkeySize)
        {
            var iterationCount = 100000;
            var saltByteArray = new byte[saltSize];
            var subkeyByteArray = Rfc2898DeriveBytes.Pbkdf2(Password, saltByteArray, iterationCount, HashAlgorithmName.SHA512, subkeySize);

            var outputByteArray = new byte[12 + saltSize + subkeySize];
            NetworkByteOrderUtility.WriteUInt32(outputByteArray.AsSpan(0, 4), (uint)KeyDerivationPrf.HMACSHA512);
            NetworkByteOrderUtility.WriteUInt32(outputByteArray.AsSpan(4, 4), (uint)iterationCount);
            NetworkByteOrderUtility.WriteUInt32(outputByteArray.AsSpan(8, 4), (uint)saltSize);
            saltByteArray.CopyTo(outputByteArray, 12);
            subkeyByteArray.CopyTo(outputByteArray, 12 + saltSize);

            return Convert.ToBase64String(outputByteArray);
        }
    }
}

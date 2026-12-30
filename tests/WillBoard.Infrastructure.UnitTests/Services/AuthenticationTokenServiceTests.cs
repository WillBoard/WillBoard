using System;
using WillBoard.Infrastructure.Services;
using Xunit;

namespace WillBoard.Infrastructure.UnitTests.Services
{
    public class AuthenticationTokenServiceTests
    {
        private static readonly Guid AccountId = Guid.Parse("00112233-4455-6677-8899-aabbccddeeff");
        private static readonly Guid AuthenticationId = Guid.Parse("ffeeddcc-bbaa-9988-7766-554433221100");

        private readonly AuthenticationTokenService _authenticationTokenService = new AuthenticationTokenService();

        [Fact]
        public void Encode_ReturnsBase64OfBothIdentifiers()
        {
            var expected = Convert.ToBase64String(Convert.FromHexString("00112233445566778899aabbccddeeffffeeddccbbaa99887766554433221100"));

            var token = _authenticationTokenService.Encode(AccountId, AuthenticationId);

            Assert.Equal(expected, token);
            Assert.Equal(44, token.Length);
        }

        [Fact]
        public void TryDecode_EncodedToken_ReturnsBothIdentifiers()
        {
            var token = _authenticationTokenService.Encode(AccountId, AuthenticationId);

            var isDecoded = _authenticationTokenService.TryDecode(token, out var accountId, out var authenticationId);

            Assert.True(isDecoded);
            Assert.Equal(AccountId, accountId);
            Assert.Equal(AuthenticationId, authenticationId);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("AAAA")]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
        public void TryDecode_InvalidLength_ReturnsFalse(string? token)
        {
            AssertNotDecoded(token);
        }

        [Theory]
        [InlineData("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!")]
        [InlineData("ABEiM0RVZneImaq7zN3u///u3cy7qpmId2ZVRDMi!!!!")]
        public void TryDecode_InvalidBase64_ReturnsFalse(string token)
        {
            AssertNotDecoded(token);
        }

        [Theory]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA==")]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
        public void TryDecode_InvalidByteCount_ReturnsFalse(string token)
        {
            AssertNotDecoded(token);
        }

        [Theory]
        [InlineData("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!")]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA==")]
        public void Decode_InvalidToken_Throws(string token)
        {
            Assert.Throws<FormatException>(() => _authenticationTokenService.Decode(token, out _, out _));
        }

        private void AssertNotDecoded(string? token)
        {
            var isDecoded = _authenticationTokenService.TryDecode(token, out var accountId, out var authenticationId);

            Assert.False(isDecoded);
            Assert.Equal(Guid.Empty, accountId);
            Assert.Equal(Guid.Empty, authenticationId);
        }
    }
}

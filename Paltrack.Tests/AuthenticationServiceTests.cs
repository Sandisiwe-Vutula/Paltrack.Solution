using Microsoft.Extensions.Configuration;
using Moq;
using Paltrack.Application.Services;
using Paltrack.Core.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace Paltrack.Tests
{
    public class AuthenticationServiceTests
    {
        private readonly Mock<IConfiguration> _configMock;
        private readonly AuthenticationService _authService;

        public AuthenticationServiceTests()
        {
            _configMock = new Mock<IConfiguration>();

            var jwtSectionMock = new Mock<IConfigurationSection>();
            jwtSectionMock.Setup(s => s["SecretKey"]).Returns("supersecretkey1234567890");
            jwtSectionMock.Setup(s => s["Issuer"]).Returns("Paltrack.Api");
            jwtSectionMock.Setup(s => s["Audience"]).Returns("Paltrack.Client");
            jwtSectionMock.Setup(s => s["ExpiryMinutes"]).Returns("60");

            _configMock.Setup(c => c.GetSection("JwtSettings")).Returns(jwtSectionMock.Object);

            _authService = new AuthenticationService(_configMock.Object);
        }

        [Fact]
        public async Task GenerateRefreshTokenAsync_ShouldReturnBase64String()
        {
            var token = await _authService.GenerateRefreshTokenAsync();

            Assert.False(string.IsNullOrWhiteSpace(token));
            var bytes = Convert.FromBase64String(token);
            Assert.Equal(32, bytes.Length);
        }

        [Fact]
        public async Task HashPasswordAsync_And_ValidatePasswordAsync_ShouldWorkTogether()
        {
            var password = "SecurePass123!";
            var hash = await _authService.HashPasswordAsync(password);

            Assert.False(string.IsNullOrWhiteSpace(hash));

            var isValid = await _authService.ValidatePasswordAsync(password, hash);
            Assert.True(isValid);

            var isInvalid = await _authService.ValidatePasswordAsync("WrongPass", hash);
            Assert.False(isInvalid);
        }
    }
}

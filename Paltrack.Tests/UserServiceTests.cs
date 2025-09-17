using Moq;
using Paltrack.Application.Services;
using Paltrack.Core.DTOs;
using Paltrack.Core.Entities;
using Paltrack.Core.Interfaces;

namespace Paltrack.Tests
{
    public class UserServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IAuthenticationService> _authServiceMock;
        private readonly Mock<IMessagePublisher> _messagePublisherMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _userRepoMock = new Mock<IUserRepository>();
            _authServiceMock = new Mock<IAuthenticationService>();
            _messagePublisherMock = new Mock<IMessagePublisher>();

            _unitOfWorkMock.Setup(u => u.Users).Returns(_userRepoMock.Object);

            _userService = new UserService(_unitOfWorkMock.Object, _authServiceMock.Object, _messagePublisherMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnSuccess_WhenCredentialsAreValid()
        {
            // Arrange
            var request = new LoginRequest { Email = "admin@paltrack.com", Password = "Admin2025!" };
            var user = new User
            {
                Id = 1,
                Email = request.Email,
                FirstName = "Sandisiwe",
                LastName = "Vutula",
                IsActive = true,
                PasswordHash = "$2a$11$PN0KbZaDGuZzKIOJBqcRauWwOCHJP5z2alqF2YhiKwNpA/QzyZG6W",
                CreatedAt = DateTime.UtcNow
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(user);
            _authServiceMock.Setup(a => a.ValidatePasswordAsync(request.Password, user.PasswordHash)).ReturnsAsync(true);
            _authServiceMock.Setup(a => a.GenerateJwtTokenAsync(user)).ReturnsAsync("jwt-token");
            _authServiceMock.Setup(a => a.GenerateRefreshTokenAsync()).ReturnsAsync("refresh-token");

            // Act
            var result = await _userService.LoginAsync(request, "127.0.0.1", "Mozilla");

            // Assert
            Assert.True(result.Success);
            Assert.Equal("jwt-token", result.Data.Token);
            Assert.Equal("refresh-token", result.Data.RefreshToken);
            Assert.Equal(user.Email, result.Data.User.Email);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnError_WhenUserNotFound()
        {
            _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User)null);

            var result = await _userService.LoginAsync(new LoginRequest { Email = "missing@paltrack.com", Password = "pass" }, "127.0.0.1", "Mozilla");

            Assert.False(result.Success);
            Assert.Equal("Invalid email or password", result.Message);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnError_WhenUserIsInactive()
        {
            var user = new User { Email = "admin@paltrack.com", IsActive = false };
            _userRepoMock.Setup(r => r.GetByEmailAsync(user.Email)).ReturnsAsync(user);

            var result = await _userService.LoginAsync(new LoginRequest { Email = user.Email, Password = "pass" }, "127.0.0.1", "Mozilla");

            Assert.False(result.Success);
            Assert.Equal("Invalid email or password", result.Message);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnError_WhenPasswordIsInvalid()
        {
            var user = new User { Email = "admin@paltrack.com", IsActive = true, PasswordHash = "hashed" };
            _userRepoMock.Setup(r => r.GetByEmailAsync(user.Email)).ReturnsAsync(user);
            _authServiceMock.Setup(a => a.ValidatePasswordAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(false);

            var result = await _userService.LoginAsync(new LoginRequest { Email = user.Email, Password = "wrong" }, "127.0.0.1", "Mozilla");

            Assert.False(result.Success);
            Assert.Equal("Invalid email or password", result.Message);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnError_WhenExceptionThrown()
        {
            _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ThrowsAsync(new Exception("DB error"));

            var result = await _userService.LoginAsync(new LoginRequest { Email = "admin@paltrack.com", Password = "pass" }, "127.0.0.1", "Mozilla");

            Assert.False(result.Success);
            Assert.StartsWith("Login failed:", result.Message);
        }
    }
}
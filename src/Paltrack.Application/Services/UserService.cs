using BCrypt.Net;
using Paltrack.Core.DTOs;
using Paltrack.Core.Entities;
using Paltrack.Core.Interfaces;

namespace Paltrack.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthenticationService _authenticationService;
    private readonly IMessagePublisher _messagePublisher;

    public UserService(
        IUnitOfWork unitOfWork,
        IAuthenticationService authenticationService,
        IMessagePublisher messagePublisher)
    {
        _unitOfWork = unitOfWork;
        _authenticationService = authenticationService;
        _messagePublisher = messagePublisher;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request, string ipAddress, string userAgent)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null || !user.IsActive)
            {
                return ApiResponse<LoginResponse>.ErrorResult("Invalid email or password");
            }

            var isValidPassword = await _authenticationService.ValidatePasswordAsync(request.Password, user.PasswordHash);
            if (!isValidPassword)
            {
                return ApiResponse<LoginResponse>.ErrorResult("Invalid email or password");
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var token = await _authenticationService.GenerateJwtTokenAsync(user);
            var refreshToken = await _authenticationService.GenerateRefreshTokenAsync();

            await _messagePublisher.PublishAsync(new Core.Messages.UserLoginMessage
            {
                UserId = user.Id,
                Email = user.Email,
                LoginTime = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent
            });

            var response = new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    IsActive = user.IsActive
                }
            };

            return ApiResponse<LoginResponse>.SuccessResult(response, "Login successful");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponse>.ErrorResult($"Login failed: {ex.Message}");
        }
    }
}


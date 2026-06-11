using FixIt.Api.DTOs.Auth;

namespace FixIt.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
    Task LogoutAsync(string userId, string refreshToken, CancellationToken cancellationToken = default);
    Task<UserResponseDto> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default);
}

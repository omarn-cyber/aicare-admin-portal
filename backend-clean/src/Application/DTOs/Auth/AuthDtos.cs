namespace AICare.Application.DTOs.Auth;

public record LoginDto(
    string Username,
    string Password
);

public record RegisterDto(
    string Username,
    string Email,
    string Password,
    string? FirstName,
    string? LastName
);

public record AuthResponseDto(
    string Token,
    string RefreshToken,
    DateTime ExpiresAt,
    UserInfoDto User
);

public record UserInfoDto(
    int Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    string FullName,
    bool IsActive
);

public record RefreshTokenDto(
    string RefreshToken
);

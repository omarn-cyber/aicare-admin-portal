namespace AICare.API.Models;

public record LoginRequest(string Username, string Password);

public record LoginResponse(
    string Token,
    string RefreshToken,
    DateTime ExpiresAt,
    UserInfo User
);

public record UserInfo(
    Guid UserId,
    string Username,
    string Email,
    string FullName,
    Guid FacilityId,
    string[] Roles
);

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string FullName,
    Guid FacilityId
);

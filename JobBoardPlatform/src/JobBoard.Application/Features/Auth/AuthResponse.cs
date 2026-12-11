namespace JobBoard.Application.Features.Auth;

public sealed record AuthResponse(
    string UserId,
    string FullName,
    string Email,
    string Role,
    string Token,
    DateTime ExpiresAtUtc);

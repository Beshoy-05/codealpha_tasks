namespace EventRegistration.Application.DTOs.Auth;

public sealed record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string UserId,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles);

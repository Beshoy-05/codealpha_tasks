using MediatR;

namespace JobBoard.Application.Features.Auth.RegisterEmployer;

public sealed record RegisterEmployerCommand(
    string FullName,
    string Email,
    string Password,
    string CompanyName,
    string? Description,
    string? Website,
    string? Location) : IRequest<AuthResponse>;

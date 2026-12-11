using MediatR;

namespace JobBoard.Application.Features.Auth.RegisterCandidate;

public sealed record RegisterCandidateCommand(
    string FullName,
    string Email,
    string Password,
    string? Headline,
    string? Location) : IRequest<AuthResponse>;

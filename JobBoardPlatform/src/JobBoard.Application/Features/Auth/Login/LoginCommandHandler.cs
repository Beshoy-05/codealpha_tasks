using JobBoard.Application.Common.Interfaces;
using JobBoard.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace JobBoard.Application.Features.Auth.Login;

public sealed class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var (token, expiresAtUtc) = jwtTokenGenerator.GenerateToken(user, roles);

        return new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            roles.FirstOrDefault() ?? string.Empty,
            token,
            expiresAtUtc);
    }
}

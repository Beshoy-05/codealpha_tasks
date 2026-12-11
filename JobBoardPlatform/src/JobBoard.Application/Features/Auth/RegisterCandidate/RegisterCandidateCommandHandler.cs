using FluentValidation;
using FluentValidation.Results;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Common;
using JobBoard.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace JobBoard.Application.Features.Auth.RegisterCandidate;

public sealed class RegisterCandidateCommandHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IJobBoardDbContext dbContext,
    IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<RegisterCandidateCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCandidateCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("An account with this email already exists.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var failures = createResult.Errors
                .Select(e => new ValidationFailure(e.Code, e.Description))
                .ToList();
            throw new ValidationException(failures);
        }

        try
        {
            if (!await roleManager.RoleExistsAsync(Roles.Candidate))
            {
                await roleManager.CreateAsync(new IdentityRole(Roles.Candidate));
            }

            var roleResult = await userManager.AddToRoleAsync(user, Roles.Candidate);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }

            var candidate = new Candidate
            {
                UserId = user.Id,
                Headline = request.Headline,
                Location = request.Location
            };

            dbContext.Candidates.Add(candidate);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await userManager.DeleteAsync(user);
            throw;
        }

        var (token, expiresAtUtc) = jwtTokenGenerator.GenerateToken(user, [Roles.Candidate]);

        return new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            Roles.Candidate,
            token,
            expiresAtUtc);
    }
}

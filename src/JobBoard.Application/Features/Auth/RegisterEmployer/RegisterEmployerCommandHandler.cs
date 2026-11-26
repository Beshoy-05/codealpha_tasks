using FluentValidation;
using FluentValidation.Results;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Common;
using JobBoard.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace JobBoard.Application.Features.Auth.RegisterEmployer;

public sealed class RegisterEmployerCommandHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IJobBoardDbContext dbContext,
    IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<RegisterEmployerCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterEmployerCommand request, CancellationToken cancellationToken)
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
            if (!await roleManager.RoleExistsAsync(Roles.Employer))
            {
                await roleManager.CreateAsync(new IdentityRole(Roles.Employer));
            }

            var roleResult = await userManager.AddToRoleAsync(user, Roles.Employer);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }

            var employer = new Employer
            {
                UserId = user.Id,
                CompanyName = request.CompanyName,
                Description = request.Description,
                Website = request.Website,
                Location = request.Location
            };

            dbContext.Employers.Add(employer);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await userManager.DeleteAsync(user);
            throw;
        }

        var (token, expiresAtUtc) = jwtTokenGenerator.GenerateToken(user, [Roles.Employer]);

        return new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            Roles.Employer,
            token,
            expiresAtUtc);
    }
}

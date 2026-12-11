using EventRegistration.Application.Abstractions;
using EventRegistration.Application.Common.Exceptions;
using EventRegistration.Application.Common.Validation;
using EventRegistration.Application.DTOs.Auth;
using EventRegistration.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace EventRegistration.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IJwtTokenGenerator jwtTokenGenerator,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateRequestAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new ConflictException("An account with this email address already exists.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            UserName = normalizedEmail
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .GroupBy(e => e.Code, e => e.Description)
                .ToDictionary(g => g.Key, g => g.ToArray());

            throw new RequestValidationException(errors);
        }

        if (!await _roleManager.RoleExistsAsync(Roles.User))
        {
            await _roleManager.CreateAsync(new IdentityRole(Roles.User));
        }

        await _userManager.AddToRoleAsync(user, Roles.User);

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user, roles);

        return new AuthResponse(
            token,
            expiresAtUtc,
            user.Id,
            user.FullName,
            user.Email!,
            roles);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateRequestAsync(request, cancellationToken);

        var normalizedEmail = request.Email.Trim();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user, roles);

        return new AuthResponse(
            token,
            expiresAtUtc,
            user.Id,
            user.FullName,
            user.Email!,
            roles);
    }
}

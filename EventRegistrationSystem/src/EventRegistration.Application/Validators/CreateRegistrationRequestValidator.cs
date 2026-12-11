using EventRegistration.Application.DTOs.Registrations;
using FluentValidation;

namespace EventRegistration.Application.Validators;

public sealed class CreateRegistrationRequestValidator : AbstractValidator<CreateRegistrationRequest>
{
    public CreateRegistrationRequestValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("EventId is required.");
    }
}

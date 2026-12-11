using EventRegistration.Application.DTOs.Events;
using EventRegistration.Domain.Entities;
using FluentValidation;

namespace EventRegistration.Application.Validators;

public sealed class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(Event.TitleMaxLength).WithMessage($"Title cannot exceed {Event.TitleMaxLength} characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(Event.DescriptionMaxLength).WithMessage($"Description cannot exceed {Event.DescriptionMaxLength} characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required.")
            .MaximumLength(Event.LocationMaxLength).WithMessage($"Location cannot exceed {Event.LocationMaxLength} characters.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.")
            .GreaterThan(x => x.StartDate).WithMessage("End date must be after start date.");
    }
}

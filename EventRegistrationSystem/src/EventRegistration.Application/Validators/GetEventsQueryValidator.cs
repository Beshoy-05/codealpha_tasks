using EventRegistration.Application.DTOs.Events;
using FluentValidation;

namespace EventRegistration.Application.Validators;

public sealed class GetEventsQueryValidator : AbstractValidator<GetEventsQuery>
{
    public const int MaxPageSize = 100;

    public GetEventsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, MaxPageSize)
            .WithMessage($"Page size must be between 1 and {MaxPageSize}.");
    }
}

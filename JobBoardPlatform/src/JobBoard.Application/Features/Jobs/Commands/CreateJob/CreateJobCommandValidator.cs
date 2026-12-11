using FluentValidation;

namespace JobBoard.Application.Features.Jobs.Command.CreateJob;

public sealed class CreateJobCommandValidator : AbstractValidator<CreateJobCommand>
{
    public CreateJobCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Job title is required.")
            .MaximumLength(200)
            .WithMessage("Job title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Job description is required.")
            .MaximumLength(4000)
            .WithMessage("Job description must not exceed 4000 characters.");

        RuleFor(x => x.Requirements)
            .NotEmpty()
            .WithMessage("Job requirements are required.")
            .MaximumLength(4000)
            .WithMessage("Job requirements must not exceed 4000 characters.");

        RuleFor(x => x.Location)
            .NotEmpty()
            .WithMessage("Job location is required.")
            .MaximumLength(200)
            .WithMessage("Job location must not exceed 200 characters.");

        RuleFor(x => x.EmploymentType)
            .IsInEnum()
            .WithMessage("Invalid employment type.");

        RuleFor(x => x.Level)
            .IsInEnum()
            .WithMessage("Invalid experience level.");

        RuleFor(x => x.Deadline)
            .GreaterThan(_ => DateTime.UtcNow)
            .When(x => x.Deadline.HasValue)
            .WithMessage("Deadline must be in the future.");
    }
}

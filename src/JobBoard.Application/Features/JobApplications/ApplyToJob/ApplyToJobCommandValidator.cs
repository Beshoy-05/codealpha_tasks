using FluentValidation;

namespace JobBoard.Application.Features.JobApplications.ApplyToJob;

public sealed class ApplyToJobCommandValidator : AbstractValidator<ApplyToJobCommand>
{
    public ApplyToJobCommandValidator()
    {
        RuleFor(x => x.JobId)
            .GreaterThan(0)
            .WithMessage("JobId must be greater than 0.");

        RuleFor(x => x.ResumeId)
            .GreaterThan(0)
            .When(x => x.ResumeId.HasValue)
            .WithMessage("ResumeId must be greater than 0.");

        RuleFor(x => x.CoverLetter)
            .MaximumLength(3000)
            .When(x => x.CoverLetter is not null)
            .WithMessage("Cover letter must not exceed 3000 characters.");
    }
}

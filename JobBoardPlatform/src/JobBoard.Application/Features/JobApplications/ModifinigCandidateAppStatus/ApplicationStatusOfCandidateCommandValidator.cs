using FluentValidation;
using JobBoard.Enums;

namespace JobBoard.Application.Features.JobApplications.ModifinigCandidateAppStatus;

public sealed class ApplicationStatusOfCandidateCommandValidator
    : AbstractValidator<ApplicationStatusOfCandidateCommand>
{
    public ApplicationStatusOfCandidateCommandValidator()
    {
        RuleFor(x => x.ApplicationId)
            .GreaterThan(0)
            .WithMessage("ApplicationId must be greater than 0.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid application status.")
            .NotEqual(ApplicationStatus.Pending)
            .WithMessage("Status must be Reviewed, Accepted, or Rejected.");
    }
}

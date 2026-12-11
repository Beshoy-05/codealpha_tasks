using FluentValidation;

namespace JobBoard.Application.Features.Jobs.Queries.GetJobs;

public sealed class GetJobQueryValidator : AbstractValidator<GetJobQuery>
{
    public GetJobQueryValidator()
    {
        RuleFor(x => x.JobId)
            .GreaterThan(0)
            .WithMessage("JobId must be greater than 0.");
    }
}

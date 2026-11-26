using FluentValidation;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllCandidadtesForSpecificJob;

public sealed class GetAllCandidadtesForSpecificJobQueryValidator
    : AbstractValidator<GetAllCandidadtesForSpecificJobQuery>
{
    public GetAllCandidadtesForSpecificJobQueryValidator()
    {
        RuleFor(x => x.JobId)
            .GreaterThan(0)
            .WithMessage("JobId must be greater than 0.");
    }
}

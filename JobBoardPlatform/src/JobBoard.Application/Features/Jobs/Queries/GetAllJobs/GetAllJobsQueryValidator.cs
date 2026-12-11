using FluentValidation;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllJobs;

public sealed class GetAllJobsQueryValidator : AbstractValidator<GetAllJobsQuery>
{
    private static readonly HashSet<string> AllowedSortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "createdAt",
        "deadline",
        "title"
    };

    public GetAllJobsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("PageNumber must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50)
            .WithMessage("PageSize must be between 1 and 50.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(100)
            .When(x => x.SearchTerm is not null)
            .WithMessage("SearchTerm must not exceed 100 characters.");

        RuleFor(x => x.Location)
            .MaximumLength(200)
            .When(x => x.Location is not null)
            .WithMessage("Location must not exceed 200 characters.");

        RuleFor(x => x.EmploymentType)
            .IsInEnum()
            .When(x => x.EmploymentType.HasValue)
            .WithMessage("Invalid employment type.");

        RuleFor(x => x.ExperienceLevel)
            .IsInEnum()
            .When(x => x.ExperienceLevel.HasValue)
            .WithMessage("Invalid experience level.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage("Invalid job status.");

        RuleFor(x => x.SortBy)
            .Must(sortBy => AllowedSortFields.Contains(sortBy!.Trim()))
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy))
            .WithMessage("SortBy must be one of: createdAt, deadline, title.");
    }
}

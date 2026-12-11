using JobBoard.Enums;
using MediatR;

namespace JobBoard.Application.Features.Jobs.Command.CreateJob;

public sealed record CreateJobCommand(
    string Title,
    string Description,
    string Requirements,
    string Location,
    EmploymentType EmploymentType,
    ExperienceLevel Level,
    DateTime? Deadline) : IRequest<int>;

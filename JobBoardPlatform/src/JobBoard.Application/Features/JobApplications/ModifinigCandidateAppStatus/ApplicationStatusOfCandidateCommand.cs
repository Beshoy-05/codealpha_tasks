using JobBoard.Enums;
using MediatR;

namespace JobBoard.Application.Features.JobApplications.ModifinigCandidateAppStatus;

public sealed record ApplicationStatusOfCandidateCommand(
    int ApplicationId,
    ApplicationStatus Status) : IRequest;

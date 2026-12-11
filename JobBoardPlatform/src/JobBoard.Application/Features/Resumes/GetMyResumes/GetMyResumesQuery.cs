using MediatR;

namespace JobBoard.Application.Features.Resumes.GetMyResumes;

public sealed record GetMyResumesQuery : IRequest<List<ResumeDto>>;

using MediatR;

namespace JobBoard.Application.Features.Resumes.DeleteResume;

public sealed record DeleteResumeCommand(int ResumeId) : IRequest;

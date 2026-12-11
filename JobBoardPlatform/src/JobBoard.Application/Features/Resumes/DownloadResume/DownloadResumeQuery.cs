using MediatR;

namespace JobBoard.Application.Features.Resumes.DownloadResume;

public sealed record DownloadResumeQuery(int ResumeId) : IRequest<DownloadedResumeResult>;

public sealed record DownloadedResumeResult(
    Stream Content,
    string ContentType,
    string FileName);

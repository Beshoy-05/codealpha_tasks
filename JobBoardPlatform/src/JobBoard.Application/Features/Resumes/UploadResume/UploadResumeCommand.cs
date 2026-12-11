using JobBoard.Application.Common.Models;
using MediatR;

namespace JobBoard.Application.Features.Resumes.UploadResume;

public sealed record UploadResumeCommand(FileUpload File) : IRequest<ResumeDto>;

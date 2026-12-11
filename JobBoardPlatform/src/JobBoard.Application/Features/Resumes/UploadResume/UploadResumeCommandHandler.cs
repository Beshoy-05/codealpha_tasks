using FluentValidation;
using FluentValidation.Results;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Application.Exceptions;
using JobBoard.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Application.Features.Resumes.UploadResume;

public sealed class UploadResumeCommandHandler(
    IJobBoardDbContext dbContext,
    ICurrentUserService currentUser,
    IResumeFileScanner resumeFileScanner,
    IFileStorageService fileStorageService)
    : IRequestHandler<UploadResumeCommand, ResumeDto>
{
    public async Task<ResumeDto> Handle(
        UploadResumeCommand request,
        CancellationToken cancellationToken)
    {
        var candidateId = currentUser.UserId;

        var candidateExists = await dbContext.Candidates
            .AnyAsync(c => c.UserId == candidateId, cancellationToken);

        if (!candidateExists)
        {
            throw new NotFoundException($"Candidate profile for user '{candidateId}' was not found.");
        }

        var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();
        var sanitizedFileName = SanitizeFileName(request.File.FileName, extension);

        // Read strictly at most MaxFileSizeBytes + 1 into memory to prevent spoofed Content-Length streams
        await using var buffer = new MemoryStream();
        await CopyLimitedAsync(
            request.File.Content,
            buffer,
            UploadResumeCommandValidator.MaxFileSizeBytes,
            cancellationToken);

        if (buffer.Length == 0)
        {
            throw new ValidationException([new ValidationFailure("File", "Uploaded file cannot be empty.")]);
        }

        // Deep security inspection: magic bytes, PDF active content, DOCX zip bombs / macros / OLE / external templates
        buffer.Position = 0;
        await resumeFileScanner.ValidateAsync(buffer, extension, cancellationToken);

        // Persist outside wwwroot with a randomized file name
        buffer.Position = 0;
        var relativePath = await fileStorageService.SaveAsync(
            buffer,
            extension,
            Path.Combine("Resumes", candidateId),
            cancellationToken);

        var resume = new Resume
        {
            CandidateId = candidateId,
            FileName = sanitizedFileName,
            FileUrl = relativePath
        };

        try
        {
            dbContext.Resumes.Add(resume);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await fileStorageService.DeleteAsync(relativePath, CancellationToken.None);
            throw;
        }

        return new ResumeDto
        {
            Id = resume.Id,
            FileName = resume.FileName,
            UploadedAt = resume.UploadedAt
        };
    }

    private static async Task CopyLimitedAsync(
        Stream source,
        Stream destination,
        long maxBytes,
        CancellationToken cancellationToken)
    {
        var chunk = new byte[81920];
        long totalRead = 0;
        int bytesRead;

        while ((bytesRead = await source.ReadAsync(chunk, cancellationToken)) > 0)
        {
            totalRead += bytesRead;
            if (totalRead > maxBytes)
            {
                throw new ValidationException(
                [
                    new ValidationFailure("File", "Resume file size must not exceed 2 MB.")
                ]);
            }

            await destination.WriteAsync(chunk.AsMemory(0, bytesRead), cancellationToken);
        }
    }

    private static string SanitizeFileName(string originalFileName, string extension)
    {
        var baseName = Path.GetFileNameWithoutExtension(Path.GetFileName(originalFileName));
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(baseName.Where(c => !invalidChars.Contains(c) && !char.IsControl(c)).ToArray()).Trim();

        if (string.IsNullOrWhiteSpace(cleaned))
        {
            cleaned = "resume";
        }

        var maxBaseLength = 255 - extension.Length;
        if (cleaned.Length > maxBaseLength)
        {
            cleaned = cleaned[..maxBaseLength];
        }

        return cleaned + extension;
    }
}

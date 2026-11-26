using FluentValidation;

namespace JobBoard.Application.Features.Resumes.UploadResume;

public sealed class UploadResumeCommandValidator : AbstractValidator<UploadResumeCommand>
{
    public const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB

    public static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".docx"
    };

    private static readonly Dictionary<string, HashSet<string>> AllowedContentTypesByExtension =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = new(StringComparer.OrdinalIgnoreCase)
            {
                "application/pdf"
            },
            [".docx"] = new(StringComparer.OrdinalIgnoreCase)
            {
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            }
        };

    public UploadResumeCommandValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("Resume file is required.");

        When(x => x.File is not null, () =>
        {
            RuleFor(x => x.File.FileName)
                .NotEmpty()
                .WithMessage("File name is required.")
                .Must(name => !name.Contains('\0'))
                .WithMessage("File name contains invalid characters.")
                .Must(HaveAllowedExtension)
                .WithMessage("Only PDF (.pdf) and Word (.docx) files are allowed.")
                .Must(NotHaveSuspiciousDoubleExtension)
                .WithMessage("File name contains a disallowed double extension.");

            RuleFor(x => x.File.Length)
                .GreaterThan(0)
                .WithMessage("Uploaded file cannot be empty.")
                .LessThanOrEqualTo(MaxFileSizeBytes)
                .WithMessage("Resume file size must not exceed 2 MB.");

            RuleFor(x => x.File)
                .Must(HaveMatchingContentType)
                .WithMessage("File content type does not match the allowed file extension.");
        });
    }

    private static bool HaveAllowedExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName);
        return !string.IsNullOrEmpty(ext) && AllowedExtensions.Contains(ext);
    }

    private static bool NotHaveSuspiciousDoubleExtension(string fileName)
    {
        var safeName = Path.GetFileName(fileName);
        var nameWithoutLastExt = Path.GetFileNameWithoutExtension(safeName);
        var secondExt = Path.GetExtension(nameWithoutLastExt);

        if (string.IsNullOrEmpty(secondExt))
        {
            return true;
        }

        var dangerousExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".exe", ".dll", ".bat", ".cmd", ".ps1", ".sh", ".js", ".vbs",
            ".scr", ".msi", ".com", ".hta", ".php", ".aspx", ".jsp", ".html", ".htm", ".svg"
        };

        return !dangerousExtensions.Contains(secondExt);
    }

    private static bool HaveMatchingContentType(Common.Models.FileUpload file)
    {
        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !AllowedContentTypesByExtension.TryGetValue(ext, out var allowedTypes))
        {
            return false;
        }

        return allowedTypes.Contains(file.ContentType);
    }
}

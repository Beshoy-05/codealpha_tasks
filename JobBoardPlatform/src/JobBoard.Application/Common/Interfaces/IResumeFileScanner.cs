namespace JobBoard.Application.Common.Interfaces;

public interface IResumeFileScanner
{
    /// <summary>
    /// Validates magic bytes, structure, and checks for malicious/active content
    /// (PDF scripts/launch actions, DOCX macros/zip bombs/embedded executables/remote templates).
    /// Throws FluentValidation.ValidationException if the file fails any security check.
    /// </summary>
    Task ValidateAsync(Stream fileStream, string extension, CancellationToken cancellationToken = default);
}

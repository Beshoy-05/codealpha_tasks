namespace JobBoard.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveAsync(
        Stream content,
        string extension,
        string subfolder,
        CancellationToken cancellationToken = default);

    Task<(Stream Content, string ContentType)> OpenReadAsync(
        string relativePath,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string relativePath,
        CancellationToken cancellationToken = default);
}

namespace Ai.Application.Abstractions.Storage;

public sealed record StoredFile(string Key);

public interface IFileStorage
{
    Task<StoredFile> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);

    Task DeleteAsync(string key, CancellationToken cancellationToken);
}

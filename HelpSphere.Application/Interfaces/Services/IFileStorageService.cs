namespace HelpSphere.Application.Interfaces.Services;

public interface IFileStorageService
{
    Task<(string StoragePath, string Url)> SaveAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
    void Delete(string storagePath);
}
namespace Streamer.Services.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType);
    Task<Stream> DownloadAsync(string blobName);
    Task DeleteAsync(string blobName);
    string GetBlobUrl(string blobName);
    Uri GetSasUrl(string blobName, TimeSpan expiresIn);
}

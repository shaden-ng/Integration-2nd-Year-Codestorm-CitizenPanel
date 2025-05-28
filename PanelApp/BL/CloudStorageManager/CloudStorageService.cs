namespace PanelApp.BL.CloudStorageManager;

using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PanelApp.BL.CloudStorageManager;

public class CloudStorageService : ICloudStorageService
{
    private readonly StorageClient _storageClient;
    private readonly string _bucketName;

    public CloudStorageService(IConfiguration configuration)
    {
        _bucketName = configuration["GoogleCloud:Storage:BucketName"];
        _storageClient = StorageClient.Create();
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
    {
        var key = $"{Guid.NewGuid()}_{fileName}";
        await _storageClient.UploadObjectAsync(_bucketName, key, contentType, fileStream);
        return key;
    }

    public async Task<Stream> DownloadFileAsync(string key)
    {
        var memoryStream = new MemoryStream();
        await _storageClient.DownloadObjectAsync(_bucketName, key, memoryStream);
        memoryStream.Position = 0;
        return memoryStream;
    }

    public string UploadFileToBucket(MemoryStream memoryStream, string filename, string contentType)
    {
        var storageObject = _storageClient.UploadObject(_bucketName, filename, contentType, memoryStream);
        // TODO: IMPORTANT: store the url (MediaLink) somewhere ...
        return storageObject.MediaLink;
    }

    public async Task<bool> DeleteFileAsync(string key)
    {
        await _storageClient.DeleteObjectAsync(_bucketName, key);
        return true;
    }

    public string GetFileUrl(string key)
    {
        return string.IsNullOrEmpty(key)
            ? null
            : $"https://storage.googleapis.com/{_bucketName}/{key}";
    }
}
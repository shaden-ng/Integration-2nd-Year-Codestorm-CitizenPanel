namespace PanelApp.BL.CloudStorageManager;

using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PanelApp.BL.CloudStorageManager;
public class CloudStorageService : ICloudStorageService
{
      private readonly StorageClient _storageClient;
    private readonly string _bucketName;
    private readonly ILogger<CloudStorageService> _logger;

    public CloudStorageService(IConfiguration configuration, ILogger<CloudStorageService> logger)
    {
        _logger = logger;

        _bucketName = configuration["GoogleCloud:Storage:BucketName"];

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        if (env != "Development")
        {
            try
            {
                _storageClient = StorageClient.Create(); // alleen in productie!
                _logger.LogInformation("✔️ StorageClient succesvol geïnitialiseerd");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Fout bij initialisatie van Google Cloud Storage client");
                throw; // in productie moet dit falen
            }
        }
        else
        {
            _logger.LogWarning("⚠️ CloudStorageService: StorageClient niet geïnitialiseerd in Development");
        }
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
    {
        try
        {
            var key = $"{Guid.NewGuid()}_{fileName}";
            await _storageClient.UploadObjectAsync(_bucketName, key, contentType, fileStream,   new UploadObjectOptions
            {
                PredefinedAcl = PredefinedObjectAcl.PublicRead // 👈 dit maakt het object automatisch publiek
            });
            return key;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Upload mislukt");
            throw new Exception($"Upload mislukt: {ex.Message}", ex);
        }
    }

    public async Task<Stream> DownloadFileAsync(string key)
    {
        try
        {
            var memoryStream = new MemoryStream();
            await _storageClient.DownloadObjectAsync(_bucketName, key, memoryStream);
            memoryStream.Position = 0;
            return memoryStream;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Download mislukt");
            throw new Exception($"Download mislukt: {ex.Message}", ex);
        }
    }

    public async Task<bool> DeleteFileAsync(string key)
    {
        try
        {
            await _storageClient.DeleteObjectAsync(_bucketName, key);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Verwijderen mislukt");
            throw new Exception($"Verwijderen mislukt: {ex.Message}", ex);
        }
    }

    public string GetFileUrl(string key)
    {
        return string.IsNullOrEmpty(key)
            ? null
            : $"https://storage.googleapis.com/{_bucketName}/{key}";
    }
}
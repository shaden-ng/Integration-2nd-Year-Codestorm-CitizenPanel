namespace PanelApp.BL.CloudStorageManager;

public interface ICloudStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);
    Task<Stream> DownloadFileAsync(string objectName);
    Task<bool> DeleteFileAsync(string objectName);
    string GetFileUrl(string objectName);
}
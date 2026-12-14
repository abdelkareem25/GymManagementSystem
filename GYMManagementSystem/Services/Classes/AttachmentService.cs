using GYMManagementSystem.Services.Interfaces;

namespace GYMManagementSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
        private static readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private readonly IWebHostEnvironment _env;
        private readonly ILogger _logger;

        public AttachmentService(IWebHostEnvironment env, ILogger logger)
        {
            _env = env;
            _logger = logger;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            //// Validate the file stream and parameters
            if (fileStream == null || !fileStream.CanRead) return null;
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("File size exceeds the maximum limit of 5MB.");
                return null;
            }
            //// Validate the file extension
            var extention = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(extention) || !_allowedExtensions.Contains(extention))
            {
                _logger.LogWarning("File extension is not allowed.");
                return null;
            }
            //// 
            var UploadFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(UploadFolderPath);
            ////
            var StoredFileName = $"{Guid.NewGuid()}{extention}";
            var filePath = Path.Combine(UploadFolderPath, StoredFileName);
            //// 
            try
            {
                await using var fileStreamToWrite = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fileStreamToWrite, ct);
                return StoredFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while uploading the file.");
                return null;
            }
        }
        
        public bool Delete(string fileName, string folderName)
        {
            if(string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return false;
            try
            {
                var filePath = Path.Combine(GetFolderPath(folderName),Path.GetFileName(fileName));
                if (!File.Exists(filePath)) return false; 
                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the file.");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(filePath)) return null;
            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
            return (new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read), contentType);
        }

        private string GetFolderPath(string folderName) => Path.Combine(_env.ContentRootPath, folderName);
    
    }
}

using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly SupabaseService _supabase;

        private const string AvatarsBucket = "avatars";
        private const string ResourcesBucket = "resources";
        private const string PostImagesBucket = "post-images";

        public FileUploadService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, string? Url)> UploadAvatarAsync(Stream fileStream, string fileName)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var userId = _supabase.UserId;
                if (string.IsNullOrEmpty(userId))
                    return (false, "User not authenticated", null);

                // Validate file type
                if (!IsImageFile(fileName))
                    return (false, "Only image files are allowed for avatars", null);

                var ext = Path.GetExtension(fileName).ToLower();
                var uniqueFileName = $"{userId}/avatar_{DateTime.UtcNow.Ticks}{ext}";

                // Convert stream to bytes
                using var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                var bytes = memoryStream.ToArray();

                // Upload to Supabase Storage
                var storage = client.Storage.From(AvatarsBucket);
                await storage.Upload(bytes, uniqueFileName, new Supabase.Storage.FileOptions
                {
                    ContentType = GetMimeType(fileName),
                    CacheControl = "3600"
                });

                // Get public URL
                var url = storage.GetPublicUrl(uniqueFileName);

                return (true, string.Empty, url);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, string? Url)> UploadResourceAsync(
            Stream fileStream,
            string fileName,
            string mimeType,
            long fileSize)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var userId = _supabase.UserId;
                if (string.IsNullOrEmpty(userId))
                    return (false, "User not authenticated", null);

                // Validate file size
                if (!IsValidFileSize(fileSize, false))
                    return (false, "File size exceeds 50MB limit", null);

                // Validate file type
                if (!IsValidFileType(fileName))
                    return (false, "File type not allowed", null);

                var ext = Path.GetExtension(fileName).ToLower();
                var uniqueFileName = $"{userId}/{DateTime.UtcNow:yyyyMMdd}/{Guid.NewGuid()}{ext}";

                // Convert stream to bytes
                using var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                var bytes = memoryStream.ToArray();

                // Upload to Supabase Storage
                var storage = client.Storage.From(ResourcesBucket);
                await storage.Upload(bytes, uniqueFileName, new Supabase.Storage.FileOptions
                {
                    ContentType = mimeType,
                    CacheControl = "3600"
                });

                // Get public URL (or signed URL for private bucket)
                var url = storage.GetPublicUrl(uniqueFileName);

                return (true, string.Empty, url);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, string? Url)> UploadPostImageAsync(Stream fileStream, string fileName)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var userId = _supabase.UserId;
                if (string.IsNullOrEmpty(userId))
                    return (false, "User not authenticated", null);

                // Validate file type
                if (!IsImageFile(fileName))
                    return (false, "Only image files are allowed", null);

                var ext = Path.GetExtension(fileName).ToLower();
                var uniqueFileName = $"{userId}/{DateTime.UtcNow:yyyyMMdd}/{Guid.NewGuid()}{ext}";

                // Convert stream to bytes
                using var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                var bytes = memoryStream.ToArray();

                // Validate size
                if (!IsValidFileSize(bytes.Length, true))
                    return (false, "Image size exceeds 5MB limit", null);

                // Upload to Supabase Storage
                var storage = client.Storage.From(PostImagesBucket);
                await storage.Upload(bytes, uniqueFileName, new Supabase.Storage.FileOptions
                {
                    ContentType = GetMimeType(fileName),
                    CacheControl = "3600"
                });

                // Get public URL
                var url = storage.GetPublicUrl(uniqueFileName);

                return (true, string.Empty, url);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> DeleteFileAsync(string bucket, string path)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var storage = client.Storage.From(bucket);
                await storage.Remove(new List<string> { path });

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<Stream?> DownloadFileAsync(string bucket, string path)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return null;

                var storage = client.Storage.From(bucket);
                var bytes = await storage.Download(path, null);

                if (bytes == null)
                    return null;

                return new MemoryStream(bytes);
            }
            catch
            {
                return null;
            }
        }

        public bool IsValidFileType(string fileName)
        {
            return AllowedFileTypes.IsValidExtension(fileName);
        }

        public bool IsValidFileSize(long fileSize, bool isImage = false)
        {
            if (isImage)
                return fileSize <= AllowedFileTypes.MaxImageSizeBytes;

            return fileSize <= AllowedFileTypes.MaxFileSizeBytes;
        }

        private static bool IsImageFile(string fileName)
        {
            return AllowedFileTypes.IsImage(fileName);
        }

        private static string GetMimeType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".7z" => "application/x-7z-compressed",
                _ => "application/octet-stream"
            };
        }
    }
}

using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("resources")]
    public class EducationalResource : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("institution_id")]
        public Guid? InstitutionId { get; set; }

        [Column("subject_id")]
        public Guid? SubjectId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("resource_type")]
        public string ResourceType { get; set; } = "other";

        [Column("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [Column("file_name")]
        public string FileName { get; set; } = string.Empty;

        [Column("file_size")]
        public long FileSize { get; set; }

        [Column("file_type")]
        public string FileType { get; set; } = string.Empty;

        [Column("mime_type")]
        public string? MimeType { get; set; }

        [Column("academic_year")]
        public string? AcademicYear { get; set; }

        [Column("semester")]
        public string? Semester { get; set; }

        [Column("download_count")]
        public int DownloadCount { get; set; }

        [Column("is_approved")]
        public bool IsApproved { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? Uploader { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public Subject? Subject { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public Institution? Institution { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public bool IsBookmarked { get; set; }

        // Display helpers
        public string UploaderName => Uploader?.FullName ?? "مستخدم";
        public string FileSizeDisplay => FormatFileSize(FileSize);
        public string ResourceTypeDisplay => GetResourceTypeDisplay(ResourceType);
        public string ResourceTypeIcon => GetResourceTypeIcon(ResourceType);
        public string FileTypeIcon => GetFileTypeIcon(FileType);
        public string TimeAgo => GetTimeAgo(CreatedAt);
        public string DownloadsDisplay => $"{DownloadCount} تحميل";

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;
            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }
            return $"{size:0.##} {sizes[order]}";
        }

        private static string GetResourceTypeDisplay(string type) => type switch
        {
            "lesson" => "درس",
            "exam" => "امتحان",
            "summary" => "ملخص",
            "exercise" => "تمرين",
            "project" => "مشروع",
            "other" => "أخرى",
            _ => "ملف"
        };

        private static string GetResourceTypeIcon(string type) => type switch
        {
            "lesson" => "📖",
            "exam" => "📝",
            "summary" => "📋",
            "exercise" => "✏️",
            "project" => "🎯",
            "other" => "📎",
            _ => "📄"
        };

        private static string GetFileTypeIcon(string fileType) => fileType.ToLower() switch
        {
            "pdf" => "📕",
            "doc" or "docx" => "📘",
            "ppt" or "pptx" => "📙",
            "xls" or "xlsx" => "📗",
            "jpg" or "jpeg" or "png" or "gif" => "🖼️",
            "zip" or "rar" => "📦",
            "txt" => "📄",
            _ => "📄"
        };

        private static string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalDays < 1) return "اليوم";
            if (timeSpan.TotalDays < 7) return $"منذ {(int)timeSpan.TotalDays} يوم";
            if (timeSpan.TotalDays < 30) return $"منذ {(int)(timeSpan.TotalDays / 7)} أسبوع";
            return dateTime.ToString("dd/MM/yyyy");
        }
    }

    public static class ResourceTypes
    {
        public const string Lesson = "lesson";
        public const string Exam = "exam";
        public const string Summary = "summary";
        public const string Exercise = "exercise";
        public const string Project = "project";
        public const string Other = "other";

        public static List<(string Value, string Display, string Icon)> All => new()
        {
            (Lesson, "درس", "📖"),
            (Exam, "امتحان", "📝"),
            (Summary, "ملخص", "📋"),
            (Exercise, "تمرين", "✏️"),
            (Project, "مشروع", "🎯"),
            (Other, "أخرى", "📎")
        };
    }

    public static class AllowedFileTypes
    {
        public static readonly string[] Documents = { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt" };
        public static readonly string[] Images = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        public static readonly string[] Archives = { ".zip", ".rar", ".7z" };

        public static string[] All => Documents.Concat(Images).Concat(Archives).ToArray();

        public const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB
        public const long MaxImageSizeBytes = 5 * 1024 * 1024; // 5 MB

        public static bool IsValidExtension(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return All.Contains(ext);
        }

        public static bool IsImage(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return Images.Contains(ext);
        }
    }
}

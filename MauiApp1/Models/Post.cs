using Postgrest.Attributes;
using Postgrest.Models;
using Newtonsoft.Json;

namespace MauiApp1.Models
{
    [Table("posts")]
    public class Post : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("post_type")]
        public string PostType { get; set; } = "discussion";

        [Column("category")]
        public string Category { get; set; } = "general";

        [Column("image_url")]
        public string? ImageUrl { get; set; }

        [Column("is_anonymous")]
        public bool IsAnonymous { get; set; }

        [Column("is_pinned")]
        public bool IsPinned { get; set; }

        [Column("is_approved")]
        public bool IsApproved { get; set; } = true;

        [Column("view_count")]
        public int ViewCount { get; set; }

        [Column("comments_count")]
        public int CommentsCount { get; set; }

        [Column("reactions_count")]
        public int ReactionsCount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties (Not mapped to DB columns)
        // Using [Reference] for Postgrest joins
        [Reference(typeof(UserProfile))]
        [JsonIgnore]
        public UserProfile? Author { get; set; }

        // Display Helpers (Explicitly ignored for Postgrest/JSON)
        [JsonIgnore]
        public string AuthorName => IsAnonymous ? "مجهول" : (Author?.FullName ?? "مستخدم");

        [JsonIgnore]
        public string AuthorAvatar => IsAnonymous ? "anonymous_avatar.png" : (Author?.AvatarUrl ?? "default_avatar.png");

        [JsonIgnore]
        public string TimeAgo => GetTimeAgo(CreatedAt);

        [JsonIgnore]
        public string ContentPreview => Content.Length > 150 ? Content.Substring(0, 150) + "..." : Content;

        [JsonIgnore]
        public bool HasImage => !string.IsNullOrEmpty(ImageUrl);

        private static string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalMinutes < 1) return "الآن";
            if (timeSpan.TotalMinutes < 60) return $"منذ {(int)timeSpan.TotalMinutes} دقيقة";
            if (timeSpan.TotalHours < 24) return $"منذ {(int)timeSpan.TotalHours} ساعة";
            if (timeSpan.TotalDays < 7) return $"منذ {(int)timeSpan.TotalDays} يوم";
            return dateTime.ToString("dd/MM/yyyy");
        }
    }
}

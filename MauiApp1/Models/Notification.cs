using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("notifications")]
    public class Notification : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("sender_id")]
        public Guid? SenderId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("body")]
        public string Body { get; set; } = string.Empty;

        [Column("notification_type")]
        public string NotificationType { get; set; } = "system";

        [Column("reference_id")]
        public Guid? ReferenceId { get; set; }

        [Column("reference_type")]
        public string? ReferenceType { get; set; }

        [Column("data")]
        public string? Data { get; set; }

        [Column("is_read")]
        public bool IsRead { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        // Navigation
        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? Sender { get; set; }

        // Display helpers
        public string SenderName => Sender?.FullName ?? "النظام";
        public string SenderAvatar => Sender?.AvatarUrl ?? "system_avatar.png";
        public string TimeAgo => GetTimeAgo(CreatedAt);
        public string Icon => GetNotificationIcon(NotificationType);
        public string IconColor => GetNotificationColor(NotificationType);
        public Color BackgroundColor => IsRead ? Colors.Transparent : Color.FromArgb("#1A1877F2");

        private static string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalMinutes < 1) return "الآن";
            if (timeSpan.TotalMinutes < 60) return $"منذ {(int)timeSpan.TotalMinutes} د";
            if (timeSpan.TotalHours < 24) return $"منذ {(int)timeSpan.TotalHours} س";
            if (timeSpan.TotalDays < 7) return $"منذ {(int)timeSpan.TotalDays} ي";
            return dateTime.ToString("dd/MM");
        }

        private static string GetNotificationIcon(string type) => type switch
        {
            "comment" => "💬",
            "reaction" => "❤️",
            "mention" => "@",
            "follow" => "👤",
            "announcement" => "📢",
            "resource" => "📁",
            "system" => "🔔",
            _ => "🔔"
        };

        private static string GetNotificationColor(string type) => type switch
        {
            "comment" => "#1877F2",
            "reaction" => "#F33E58",
            "mention" => "#31A24C",
            "follow" => "#1877F2",
            "announcement" => "#F7B928",
            "resource" => "#6C5CE7",
            "system" => "#666666",
            _ => "#666666"
        };
    }

    public static class NotificationTypes
    {
        public const string Comment = "comment";
        public const string Reaction = "reaction";
        public const string Mention = "mention";
        public const string Follow = "follow";
        public const string Announcement = "announcement";
        public const string Resource = "resource";
        public const string System = "system";
    }

    [Table("bookmarks")]
    public class Bookmark : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("post_id")]
        public Guid? PostId { get; set; }

        [Column("resource_id")]
        public Guid? ResourceId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        // Navigation
        [Newtonsoft.Json.JsonIgnore]
        public Post? Post { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public EducationalResource? Resource { get; set; }

        // Helpers
        public bool IsPostBookmark => PostId.HasValue;
        public bool IsResourceBookmark => ResourceId.HasValue;
    }

    [Table("user_follows")]
    public class UserFollow : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("follower_id")]
        public Guid FollowerId { get; set; }

        [Column("following_id")]
        public Guid FollowingId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        // Navigation
        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? Follower { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? Following { get; set; }
    }

    [Table("device_tokens")]
    public class DeviceToken : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("token")]
        public string Token { get; set; } = string.Empty;

        [Column("platform")]
        public string Platform { get; set; } = "android";

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}

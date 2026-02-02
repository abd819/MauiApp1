using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("comments")]
    public class Comment : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("post_id")]
        public Guid PostId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("parent_comment_id")]
        public Guid? ParentCommentId { get; set; }

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("is_anonymous")]
        public bool IsAnonymous { get; set; }

        [Column("is_approved")]
        public bool IsApproved { get; set; } = true;

        [Column("reactions_count")]
        public int ReactionsCount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties (not mapped to DB)
        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? Author { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public List<Comment> Replies { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public Dictionary<string, int> ReactionCounts { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public string? UserReaction { get; set; }

        // Display helpers
        public string AuthorName => IsAnonymous ? "مجهول" : (Author?.FullName ?? "مستخدم");
        public string AuthorAvatar => IsAnonymous ? "anonymous_avatar.png" : (Author?.AvatarUrl ?? "default_avatar.png");
        public string TimeAgo => GetTimeAgo(CreatedAt);
        public bool HasReplies => Replies.Count > 0;
        public int RepliesCount => Replies.Count;
        public bool IsReply => ParentCommentId.HasValue;

        private static string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalMinutes < 1) return "الآن";
            if (timeSpan.TotalMinutes < 60) return $"منذ {(int)timeSpan.TotalMinutes} د";
            if (timeSpan.TotalHours < 24) return $"منذ {(int)timeSpan.TotalHours} س";
            if (timeSpan.TotalDays < 7) return $"منذ {(int)timeSpan.TotalDays} ي";
            return dateTime.ToString("dd/MM/yyyy");
        }
    }
}

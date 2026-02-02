using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("teachers")]
    public class Teacher : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("institution_id")]
        public Guid InstitutionId { get; set; }

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("department")]
        public string? Department { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("subjects")]
        public string[]? Subjects { get; set; }

        [Column("avatar_url")]
        public string? AvatarUrl { get; set; }

        [Column("average_rating")]
        public decimal AverageRating { get; set; }

        [Column("total_ratings")]
        public int TotalRatings { get; set; }

        [Column("is_verified")]
        public bool IsVerified { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        [Newtonsoft.Json.JsonIgnore]
        public Institution? Institution { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public List<TeacherRating> Ratings { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public List<Post> RelatedPosts { get; set; } = new();

        // Display helpers
        public string AvatarDisplay => AvatarUrl ?? "default_teacher.png";
        public string SubjectsDisplay => Subjects != null && Subjects.Length > 0
            ? string.Join("، ", Subjects)
            : "غير محدد";
        public string RatingDisplay => AverageRating > 0
            ? $"{AverageRating:F1}/5 ({TotalRatings} تقييم)"
            : "لا توجد تقييمات";
        public string RatingStars => GetRatingStars(AverageRating);
        public bool HasRatings => TotalRatings > 0;

        private static string GetRatingStars(decimal rating)
        {
            int fullStars = (int)rating;
            bool hasHalfStar = rating - fullStars >= 0.5m;
            int emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0);

            return new string('★', fullStars) +
                   (hasHalfStar ? "☆" : "") +
                   new string('☆', emptyStars);
        }
    }

    [Table("teacher_ratings")]
    public class TeacherRating : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("teacher_id")]
        public Guid TeacherId { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("overall_rating")]
        public int OverallRating { get; set; }

        [Column("teaching_quality")]
        public int? TeachingQuality { get; set; }

        [Column("accessibility")]
        public int? Accessibility { get; set; }

        [Column("grading_fairness")]
        public int? GradingFairness { get; set; }

        [Column("review")]
        public string? Review { get; set; }

        [Column("is_anonymous")]
        public bool IsAnonymous { get; set; } = true;

        [Column("subject_name")]
        public string? SubjectName { get; set; }

        [Column("semester")]
        public string? Semester { get; set; }

        [Column("academic_year")]
        public string? AcademicYear { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        // Navigation
        [Newtonsoft.Json.JsonIgnore]
        public UserProfile? User { get; set; }

        // Display helpers
        public string AuthorName => IsAnonymous ? "مجهول" : (User?.FullName ?? "مستخدم");
        public string OverallRatingStars => new string('★', OverallRating) + new string('☆', 5 - OverallRating);
        public string TimeAgo => GetTimeAgo(CreatedAt);

        private static string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.TotalDays < 1) return "اليوم";
            if (timeSpan.TotalDays < 7) return $"منذ {(int)timeSpan.TotalDays} يوم";
            if (timeSpan.TotalDays < 30) return $"منذ {(int)(timeSpan.TotalDays / 7)} أسبوع";
            if (timeSpan.TotalDays < 365) return $"منذ {(int)(timeSpan.TotalDays / 30)} شهر";
            return dateTime.ToString("yyyy/MM");
        }
    }

    public static class RatingCriteria
    {
        public static readonly Dictionary<string, string> Names = new()
        {
            { "teaching_quality", "جودة التدريس" },
            { "accessibility", "سهولة التواصل" },
            { "grading_fairness", "عدالة التقييم" }
        };
    }
}

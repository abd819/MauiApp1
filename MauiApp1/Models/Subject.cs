using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("subjects")]
    public class Subject : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("institution_id")]
        public Guid? InstitutionId { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("code")]
        public string? Code { get; set; }

        [Column("department")]
        public string? Department { get; set; }

        [Column("credits")]
        public int? Credits { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("semester_offered")]
        public string? SemesterOffered { get; set; }

        [Column("year_of_study")]
        public int? YearOfStudy { get; set; }

        [Column("difficulty_rating")]
        public decimal DifficultyRating { get; set; }

        [Column("total_ratings")]
        public int TotalRatings { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        [Newtonsoft.Json.JsonIgnore]
        public Institution? Institution { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public List<Post> RelatedPosts { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public List<EducationalResource> Resources { get; set; } = new();

        [Newtonsoft.Json.JsonIgnore]
        public List<Teacher> Teachers { get; set; } = new();

        // Alias for SemesterOffered
        [Newtonsoft.Json.JsonIgnore]
        public string? Semester
        {
            get => SemesterOffered;
            set => SemesterOffered = value;
        }

        // Display helpers
        public string CodeDisplay => !string.IsNullOrEmpty(Code) ? $"[{Code}]" : "";
        public string FullName => !string.IsNullOrEmpty(Code) ? $"{Code} - {Name}" : Name;
        public string CreditsDisplay => Credits.HasValue ? $"{Credits} وحدات" : "غير محدد";
        public string YearDisplay => YearOfStudy.HasValue ? $"السنة {YearOfStudy}" : "";
        public string DifficultyDisplay => GetDifficultyDisplay(DifficultyRating);
        public string DifficultyColor => GetDifficultyColor(DifficultyRating);

        private static string GetDifficultyDisplay(decimal rating)
        {
            if (rating == 0) return "غير مصنف";
            if (rating <= 2) return "سهل";
            if (rating <= 3) return "متوسط";
            if (rating <= 4) return "صعب";
            return "صعب جداً";
        }

        private static string GetDifficultyColor(decimal rating)
        {
            if (rating == 0) return "#666666";
            if (rating <= 2) return "#31A24C";
            if (rating <= 3) return "#F7B928";
            if (rating <= 4) return "#E9710F";
            return "#F33E58";
        }
    }

    public static class Semesters
    {
        public const string First = "S1";
        public const string Second = "S2";
        public const string Both = "S1-S2";
        public const string Summer = "Summer";

        public static readonly Dictionary<string, string> Names = new()
        {
            { First, "الفصل الأول" },
            { Second, "الفصل الثاني" },
            { Both, "كلا الفصلين" },
            { Summer, "الفصل الصيفي" }
        };

        public static List<(string Value, string Display)> All => new()
        {
            (First, Names[First]),
            (Second, Names[Second]),
            (Both, Names[Both]),
            (Summer, Names[Summer])
        };
    }
}

using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("institutions")]
    public class Institution : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("short_name")]
        public string? ShortName { get; set; }

        [Column("logo_url")]
        public string? LogoUrl { get; set; }

        [Column("website")]
        public string? Website { get; set; }

        [Column("country")]
        public string Country { get; set; } = "موريتانيا";

        [Column("city")]
        public string? City { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("type")]
        public string Type { get; set; } = "university";

        [Column("student_count")]
        public int StudentCount { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // UI State
        public bool IsSelected { get; set; }

        // Display helpers
        public string LogoDisplay => LogoUrl ?? "default_university.png";
        public string LocationDisplay => !string.IsNullOrEmpty(City) ? $"{City}, {Country}" : Country;

        public string TypeIcon => Type switch
        {
            "grande_ecole" => "🏛️",
            "institute" => "🏫",
            _ => "🎓"
        };

        public Color BackgroundColor => IsSelected ? Color.FromArgb("#2A2555") : Color.FromArgb("#1A1A1A");
        public Color SelectionColor => IsSelected ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");
    }
}

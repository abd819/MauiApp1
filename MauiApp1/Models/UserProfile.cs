using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("user_profiles")]
    public class UserProfile : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("avatar_url")]
        public string? AvatarUrl { get; set; }

        [Column("role")]
        public string Role { get; set; } = "student";

        [Column("bio")]
        public string? Bio { get; set; }

        [Column("year_of_study")]
        public int? YearOfStudy { get; set; }

        [Column("institution_id")]
        public Guid? InstitutionId { get; set; }

        [Column("department")]
        public string? Department { get; set; }

        [Column("academic_year")]
        public string? AcademicYear { get; set; }

        [Column("is_verified")]
        public bool IsVerified { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        // Display helpers (Not mapped)
        [Newtonsoft.Json.JsonIgnore]
        public string DisplayName => IsAnonymous ? "مجهول" : FullName;

        [Newtonsoft.Json.JsonIgnore]
        public string AvatarDisplay => string.IsNullOrEmpty(AvatarUrl) ? "default_avatar.png" : AvatarUrl;

        [Newtonsoft.Json.JsonIgnore]
        public string RoleDisplay => Role switch
        {
            "student" => "طالب",
            "teacher" => "أستاذ",
            "admin" => "مدير",
            "moderator" => "مشرف",
            _ => "طالب"
        };

        [Newtonsoft.Json.JsonIgnore]
        public string YearDisplay => YearOfStudy.HasValue ? $"السنة {YearOfStudy}" : "";

        // UI specific properties
        [Newtonsoft.Json.JsonIgnore]
        public bool IsAnonymous { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public Institution? Institution { get; set; }
    }
}

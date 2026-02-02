using System;
using System.Collections.Generic;
using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("notes")]
    public class Note : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid id { get; set; }

        [Column("title")]
        public string title { get; set; } = string.Empty;

        [Column("content")]
        public string content { get; set; } = string.Empty;

        [Column("link")]
        public string link { get; set; } = string.Empty;

        [Column("user_id")]
        public Guid user_id { get; set; }

        [Column("is_favorite")]
        public bool is_favorite { get; set; }

        [Column("created_at")]
        public DateTime created_at { get; set; }

        [Column("updated_at")]
        public DateTime updated_at { get; set; }

        [Column("category")]
        public string category { get; set; } = "General";

        [Column("tags")]
        public string tags { get; set; } = string.Empty; // Comma-separated tags

        [Column("image_path")]
        public string image_path { get; set; } = string.Empty;

        [Column("color")]
        public string color { get; set; } = "#1E1E1E"; // Default dark color

        // Helper property to get tags as list (NOT a database column)
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public List<string> TagsList => string.IsNullOrWhiteSpace(tags) 
            ? new List<string>() 
            : new List<string>(tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
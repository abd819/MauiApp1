using System;
using System.Collections.Generic;
using SQLite;

namespace MauiApp1.Models
{
    /// <summary>
    /// Local SQLite model for offline note storage
    /// </summary>
    [Table("notes_local")]
    public class NoteLocal
    {
        [PrimaryKey]
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Link { get; set; } = string.Empty;

        public Guid UserId { get; set; }

        public bool IsFavorite { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string Category { get; set; } = "General";

        public string Tags { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        public string Color { get; set; } = "#1E1E1E";

        public bool IsSynced { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        // Convert from Supabase Note to Local Note
        public static NoteLocal FromNote(Note note)
        {
            return new NoteLocal
            {
                Id = note.id,
                Title = note.title,
                Content = note.content,
                Link = note.link,
                UserId = note.user_id,
                IsFavorite = note.is_favorite,
                CreatedAt = note.created_at,
                UpdatedAt = note.updated_at,
                Category = note.category,
                Tags = note.tags,
                ImagePath = note.image_path,
                Color = note.color,
                IsSynced = true,
                IsDeleted = false
            };
        }

        // Convert to Supabase Note
        public Note ToNote()
        {
            return new Note
            {
                id = this.Id,
                title = this.Title,
                content = this.Content,
                link = this.Link,
                user_id = this.UserId,
                is_favorite = this.IsFavorite,
                created_at = this.CreatedAt,
                updated_at = this.UpdatedAt,
                category = this.Category,
                tags = this.Tags,
                image_path = this.ImagePath,
                color = this.Color
            };
        }
    }
}

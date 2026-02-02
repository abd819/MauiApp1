using Postgrest.Attributes;
using Postgrest.Models;

namespace MauiApp1.Models
{
    [Table("reactions")]
    public class Reaction : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("post_id")]
        public Guid? PostId { get; set; }

        [Column("comment_id")]
        public Guid? CommentId { get; set; }

        [Column("reaction_type")]
        public string ReactionType { get; set; } = "like";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    public static class ReactionTypes
    {
        public const string Like = "like";
        public const string Love = "love";
        public const string Haha = "haha";
        public const string Wow = "wow";
        public const string Sad = "sad";
        public const string Angry = "angry";
        public const string Helpful = "helpful";

        public static readonly Dictionary<string, string> Emojis = new()
        {
            { Like, "👍" },
            { Love, "❤️" },
            { Haha, "😂" },
            { Wow, "😮" },
            { Sad, "😢" },
            { Angry, "😠" },
            { Helpful, "🙏" }
        };

        public static readonly Dictionary<string, string> Names = new()
        {
            { Like, "إعجاب" },
            { Love, "أحببته" },
            { Haha, "مضحك" },
            { Wow, "مذهل" },
            { Sad, "حزين" },
            { Angry, "غاضب" },
            { Helpful, "مفيد" }
        };

        public static readonly Dictionary<string, string> Colors = new()
        {
            { Like, "#1877F2" },
            { Love, "#F33E58" },
            { Haha, "#F7B928" },
            { Wow, "#F7B928" },
            { Sad, "#F7B928" },
            { Angry, "#E9710F" },
            { Helpful, "#31A24C" }
        };

        public static List<(string Type, string Emoji, string Name, string Color)> All => new()
        {
            (Like, Emojis[Like], Names[Like], Colors[Like]),
            (Love, Emojis[Love], Names[Love], Colors[Love]),
            (Haha, Emojis[Haha], Names[Haha], Colors[Haha]),
            (Wow, Emojis[Wow], Names[Wow], Colors[Wow]),
            (Sad, Emojis[Sad], Names[Sad], Colors[Sad]),
            (Angry, Emojis[Angry], Names[Angry], Colors[Angry]),
            (Helpful, Emojis[Helpful], Names[Helpful], Colors[Helpful])
        };

        public static string GetEmoji(string type) => Emojis.GetValueOrDefault(type, "👍");
        public static string GetName(string type) => Names.GetValueOrDefault(type, "إعجاب");
        public static string GetColor(string type) => Colors.GetValueOrDefault(type, "#1877F2");
    }
}

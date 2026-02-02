using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class ReactionService : IReactionService
    {
        private readonly SupabaseService _supabase;

        public ReactionService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<Dictionary<string, int>> GetReactionCountsAsync(Guid? postId = null, Guid? commentId = null)
        {
            var counts = new Dictionary<string, int>
            {
                { ReactionTypes.Like, 0 },
                { ReactionTypes.Love, 0 },
                { ReactionTypes.Haha, 0 },
                { ReactionTypes.Wow, 0 },
                { ReactionTypes.Sad, 0 },
                { ReactionTypes.Angry, 0 },
                { ReactionTypes.Helpful, 0 }
            };

            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return counts;

                Postgrest.Responses.ModeledResponse<Reaction>? response;

                if (postId.HasValue)
                    response = await client.From<Reaction>()
                        .Filter("post_id", Postgrest.Constants.Operator.Equals, postId.Value.ToString())
                        .Get();
                else if (commentId.HasValue)
                    response = await client.From<Reaction>()
                        .Filter("comment_id", Postgrest.Constants.Operator.Equals, commentId.Value.ToString())
                        .Get();
                else
                    return counts;
                var reactions = response.Models;

                foreach (var reaction in reactions)
                {
                    if (counts.ContainsKey(reaction.ReactionType))
                        counts[reaction.ReactionType]++;
                }

                return counts;
            }
            catch
            {
                return counts;
            }
        }

        public async Task<string?> GetUserReactionAsync(Guid userId, Guid? postId = null, Guid? commentId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return null;

                var query = client.From<Reaction>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString());

                if (postId.HasValue)
                    query = query.Filter("post_id", Postgrest.Constants.Operator.Equals, postId.Value.ToString());
                else if (commentId.HasValue)
                    query = query.Filter("comment_id", Postgrest.Constants.Operator.Equals, commentId.Value.ToString());
                else
                    return null;

                var response = await query.Get();
                return response.Models.FirstOrDefault()?.ReactionType;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool Success, string Error)> AddReactionAsync(
            Guid userId,
            string reactionType,
            Guid? postId = null,
            Guid? commentId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                // Remove existing reaction first
                await RemoveReactionAsync(userId, postId, commentId);

                var reaction = new Reaction
                {
                    UserId = userId,
                    PostId = postId,
                    CommentId = commentId,
                    ReactionType = reactionType,
                    CreatedAt = DateTime.UtcNow
                };

                await client.From<Reaction>().Insert(reaction);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> RemoveReactionAsync(
            Guid userId,
            Guid? postId = null,
            Guid? commentId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var query = client.From<Reaction>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString());

                if (postId.HasValue)
                    query = query.Filter("post_id", Postgrest.Constants.Operator.Equals, postId.Value.ToString());
                else if (commentId.HasValue)
                    query = query.Filter("comment_id", Postgrest.Constants.Operator.Equals, commentId.Value.ToString());

                await query.Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> ToggleReactionAsync(
            Guid userId,
            string reactionType,
            Guid? postId = null,
            Guid? commentId = null)
        {
            try
            {
                var currentReaction = await GetUserReactionAsync(userId, postId, commentId);

                if (currentReaction == reactionType)
                {
                    // Same reaction - remove it
                    return await RemoveReactionAsync(userId, postId, commentId);
                }
                else
                {
                    // Different or no reaction - add/change it
                    return await AddReactionAsync(userId, reactionType, postId, commentId);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}

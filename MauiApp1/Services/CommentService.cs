using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class CommentService : ICommentService
    {
        private readonly SupabaseService _supabase;

        public CommentService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<Comment> Data)> GetCommentsAsync(
            Guid postId,
            int page = 1,
            int pageSize = 50)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<Comment>());

                // Get top-level comments (no parent)
                var response = await client.From<Comment>()
                    .Filter("post_id", Postgrest.Constants.Operator.Equals, postId.ToString())
                    .Filter("parent_comment_id", Postgrest.Constants.Operator.Is, "null")
                    .Filter("is_approved", Postgrest.Constants.Operator.Equals, "true")
                    .Order("created_at", Postgrest.Constants.Ordering.Ascending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var comments = response.Models;

                // Load author info and replies for each comment
                foreach (var comment in comments)
                {
                    // Load author
                    if (!comment.IsAnonymous)
                    {
                        var authorResponse = await client.From<UserProfile>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, comment.UserId.ToString())
                            .Single();
                        comment.Author = authorResponse;
                    }

                    // Load replies
                    comment.Replies = await GetRepliesAsync(comment.Id);
                }

                return (true, string.Empty, comments);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<Comment>());
            }
        }

        public async Task<List<Comment>> GetRepliesAsync(Guid commentId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<Comment>();

                var response = await client.From<Comment>()
                    .Filter("parent_comment_id", Postgrest.Constants.Operator.Equals, commentId.ToString())
                    .Filter("is_approved", Postgrest.Constants.Operator.Equals, "true")
                    .Order("created_at", Postgrest.Constants.Ordering.Ascending)
                    .Get();

                var replies = response.Models;

                // Load author info for each reply
                foreach (var reply in replies)
                {
                    if (!reply.IsAnonymous)
                    {
                        var authorResponse = await client.From<UserProfile>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, reply.UserId.ToString())
                            .Single();
                        reply.Author = authorResponse;
                    }
                }

                return replies;
            }
            catch
            {
                return new List<Comment>();
            }
        }

        public async Task<(bool Success, string Error, Comment? Created)> CreateCommentAsync(Comment comment)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                comment.CreatedAt = DateTime.UtcNow;
                comment.UpdatedAt = DateTime.UtcNow;

                var response = await client.From<Comment>().Insert(comment);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdateCommentAsync(Comment comment)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                comment.UpdatedAt = DateTime.UtcNow;

                await client.From<Comment>()
                    .Where(c => c.Id == comment.Id)
                    .Update(comment);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> DeleteCommentAsync(Guid commentId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<Comment>()
                    .Where(c => c.Id == commentId)
                    .Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}

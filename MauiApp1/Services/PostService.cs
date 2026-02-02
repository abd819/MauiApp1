using MauiApp1.Models;
using MauiApp1.Services.Interfaces;
using static Postgrest.Constants;

namespace MauiApp1.Services
{
    public class PostService : IPostService
    {
        private readonly SupabaseService _supabase;

        public PostService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<Post> Data)> GetFeedAsync(
            Guid? institutionId = null,
            string? category = null,
            string? postType = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<Post>());

                // We use Select("*", "user_id(*)") to perform the join with profiles
                var query = client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Order("created_at", Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1);

                if (!string.IsNullOrEmpty(category))
                    query = query.Filter("category", Operator.Equals, category);

                if (!string.IsNullOrEmpty(postType))
                    query = query.Filter("post_type", Operator.Equals, postType);

                var response = await query.Get();
                return (true, string.Empty, response.Models);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<Post>());
            }
        }

        public async Task<(bool Success, string Error, Post? Data)> GetPostByIdAsync(Guid postId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var response = await client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Filter("id", Operator.Equals, postId.ToString())
                    .Single();

                return (true, string.Empty, response);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, Post? Created)> CreatePostAsync(Post post)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                // --- PROFILE SAFETY CHECK ---
                // Ensure a profile exists in user_profiles before inserting the post (prevents 23503)
                var profileCheck = await client.From<UserProfile>()
                    .Filter("id", Operator.Equals, post.UserId.ToString())
                    .Get();

                if (!profileCheck.Models.Any())
                {
                    // Profile missing (Legacy user or trigger delay) - Create it now
                    var newProfile = new UserProfile
                    {
                        Id = post.UserId,
                        FullName = "Utilisateur", // Fallback name
                        Email = _supabase.UserEmail,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await client.From<UserProfile>().Insert(newProfile);
                }
                // -----------------------------

                post.CreatedAt = DateTime.UtcNow;
                post.UpdatedAt = DateTime.UtcNow;

                // We insert the post. The model now only contains DB columns.
                var response = await client.From<Post>().Insert(post);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdatePostAsync(Post post)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                post.UpdatedAt = DateTime.UtcNow;
                await client.From<Post>()
                    .Where(p => p.Id == post.Id)
                    .Update(post);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> DeletePostAsync(Guid postId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<Post>()
                    .Where(p => p.Id == postId)
                    .Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Remaining search/filter methods simplified to use the new join logic if needed
        public async Task<List<Post>> SearchPostsAsync(string query, Guid? institutionId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return new List<Post>();

                var response = await client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Filter("is_approved", Operator.Equals, "true")
                    .Filter("title", Operator.ILike, $"%{query}%")
                    .Order("created_at", Ordering.Descending)
                    .Limit(50)
                    .Get();

                return response.Models;
            }
            catch { return new List<Post>(); }
        }

        public async Task<List<Post>> GetUserPostsAsync(Guid userId, int page = 1, int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return new List<Post>();

                var response = await client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Filter("user_id", Operator.Equals, userId.ToString())
                    .Order("created_at", Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                return response.Models;
            }
            catch { return new List<Post>(); }
        }

        public async Task<List<Post>> GetPostsByTeacherAsync(Guid teacherId, int page = 1, int pageSize = 20)
        {
            return await GetFilteredPostsAsync("teacher_id", teacherId.ToString(), page, pageSize);
        }

        public async Task<List<Post>> GetPostsBySubjectAsync(Guid subjectId, int page = 1, int pageSize = 20)
        {
            return await GetFilteredPostsAsync("subject_id", subjectId.ToString(), page, pageSize);
        }

        public async Task<List<Post>> GetPinnedPostsAsync(Guid? institutionId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return new List<Post>();

                var response = await client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Filter("is_pinned", Operator.Equals, "true")
                    .Filter("is_approved", Operator.Equals, "true")
                    .Order("created_at", Ordering.Descending)
                    .Get();

                return response.Models;
            }
            catch { return new List<Post>(); }
        }

        private async Task<List<Post>> GetFilteredPostsAsync(string column, string value, int page, int pageSize)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return new List<Post>();

                var response = await client.From<Post>()
                    .Select("*, Author:user_id(*)")
                    .Filter(column, Operator.Equals, value)
                    .Filter("is_approved", Operator.Equals, "true")
                    .Order("created_at", Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                return response.Models;
            }
            catch { return new List<Post>(); }
        }

        public async Task<bool> IncrementViewCountAsync(Guid postId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return false;

                // SQL RPC or simple update - here we just update
                var (success, _, post) = await GetPostByIdAsync(postId);
                if (post == null) return false;

                post.ViewCount++;
                await UpdatePostAsync(post);
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> TogglePinAsync(Guid postId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null) return false;

                var (success, _, post) = await GetPostByIdAsync(postId);
                if (post == null) return false;

                post.IsPinned = !post.IsPinned;
                await UpdatePostAsync(post);
                return true;
            }
            catch { return false; }
        }
    }
}

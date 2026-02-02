using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly SupabaseService _supabase;

        public UserProfileService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, UserProfile? Data)> GetProfileAsync(Guid userId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var response = await client.From<UserProfile>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Single();

                if (response != null && response.InstitutionId.HasValue)
                {
                    var institutionResponse = await client.From<Institution>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, response.InstitutionId.Value.ToString())
                        .Single();
                    response.Institution = institutionResponse;
                }

                return (true, string.Empty, response);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, UserProfile? Created)> CreateProfileAsync(UserProfile profile)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                profile.CreatedAt = DateTime.UtcNow;
                profile.UpdatedAt = DateTime.UtcNow;

                var response = await client.From<UserProfile>().Insert(profile);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdateProfileAsync(UserProfile profile)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                profile.UpdatedAt = DateTime.UtcNow;

                await client.From<UserProfile>()
                    .Where(p => p.Id == profile.Id)
                    .Update(profile);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> IsFollowingAsync(Guid followerId, Guid followingId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return false;

                var response = await client.From<UserFollow>()
                    .Filter("follower_id", Postgrest.Constants.Operator.Equals, followerId.ToString())
                    .Filter("following_id", Postgrest.Constants.Operator.Equals, followingId.ToString())
                    .Get();

                return response.Models.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool Success, string Error)> FollowUserAsync(Guid followerId, Guid followingId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                if (followerId == followingId)
                    return (false, "Cannot follow yourself");

                var follow = new UserFollow
                {
                    FollowerId = followerId,
                    FollowingId = followingId,
                    CreatedAt = DateTime.UtcNow
                };

                await client.From<UserFollow>().Insert(follow);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> UnfollowUserAsync(Guid followerId, Guid followingId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<UserFollow>()
                    .Filter("follower_id", Postgrest.Constants.Operator.Equals, followerId.ToString())
                    .Filter("following_id", Postgrest.Constants.Operator.Equals, followingId.ToString())
                    .Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<List<UserProfile>> GetFollowersAsync(Guid userId, int page = 1, int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<UserProfile>();

                var response = await client.From<UserFollow>()
                    .Filter("following_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var followers = new List<UserProfile>();
                foreach (var follow in response.Models)
                {
                    var profileResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, follow.FollowerId.ToString())
                        .Single();
                    if (profileResponse != null)
                        followers.Add(profileResponse);
                }

                return followers;
            }
            catch
            {
                return new List<UserProfile>();
            }
        }

        public async Task<List<UserProfile>> GetFollowingAsync(Guid userId, int page = 1, int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<UserProfile>();

                var response = await client.From<UserFollow>()
                    .Filter("follower_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var following = new List<UserProfile>();
                foreach (var follow in response.Models)
                {
                    var profileResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, follow.FollowingId.ToString())
                        .Single();
                    if (profileResponse != null)
                        following.Add(profileResponse);
                }

                return following;
            }
            catch
            {
                return new List<UserProfile>();
            }
        }
    }

    public class InstitutionService : IInstitutionService
    {
        private readonly SupabaseService _supabase;

        public InstitutionService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<List<Institution>> GetAllInstitutionsAsync()
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<Institution>();

                var response = await client.From<Institution>()
                    .Filter("is_active", Postgrest.Constants.Operator.Equals, "true")
                    .Order("name", Postgrest.Constants.Ordering.Ascending)
                    .Get();

                return response.Models;
            }
            catch
            {
                return new List<Institution>();
            }
        }

        public async Task<Institution?> GetInstitutionByIdAsync(Guid institutionId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return null;

                var response = await client.From<Institution>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, institutionId.ToString())
                    .Single();

                return response;
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<Institution>> SearchInstitutionsAsync(string query)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<Institution>();

                var response = await client.From<Institution>()
                    .Filter("is_active", Postgrest.Constants.Operator.Equals, "true")
                    .Filter("name", Postgrest.Constants.Operator.ILike, $"%{query}%")
                    .Order("name", Postgrest.Constants.Ordering.Ascending)
                    .Get();

                return response.Models;
            }
            catch
            {
                return new List<Institution>();
            }
        }
    }
}

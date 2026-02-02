using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class NotificationAppService : INotificationService
    {
        private readonly SupabaseService _supabase;

        public NotificationAppService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<Notification> Data)> GetNotificationsAsync(
            Guid userId,
            int page = 1,
            int pageSize = 50)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<Notification>());

                var response = await client.From<Notification>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var notifications = response.Models;

                // Load sender info
                foreach (var notification in notifications.Where(n => n.SenderId.HasValue))
                {
                    var senderResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, notification.SenderId!.Value.ToString())
                        .Single();
                    notification.Sender = senderResponse;
                }

                return (true, string.Empty, notifications);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<Notification>());
            }
        }

        public async Task<int> GetUnreadCountAsync(Guid userId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return 0;

                var response = await client.From<Notification>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Filter("is_read", Postgrest.Constants.Operator.Equals, "false")
                    .Get();

                return response.Models.Count;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<(bool Success, string Error)> MarkAsReadAsync(Guid notificationId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var notification = await client.From<Notification>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, notificationId.ToString())
                    .Single();

                if (notification != null)
                {
                    notification.IsRead = true;
                    await client.From<Notification>()
                        .Where(n => n.Id == notificationId)
                        .Update(notification);
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> MarkAllAsReadAsync(Guid userId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var response = await client.From<Notification>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Filter("is_read", Postgrest.Constants.Operator.Equals, "false")
                    .Get();

                foreach (var notification in response.Models)
                {
                    notification.IsRead = true;
                    await client.From<Notification>()
                        .Where(n => n.Id == notification.Id)
                        .Update(notification);
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> DeleteNotificationAsync(Guid notificationId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<Notification>()
                    .Where(n => n.Id == notificationId)
                    .Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> CreateNotificationAsync(Notification notification)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                notification.CreatedAt = DateTime.UtcNow;
                notification.IsRead = false;

                await client.From<Notification>().Insert(notification);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }

    public class BookmarkService : IBookmarkService
    {
        private readonly SupabaseService _supabase;

        public BookmarkService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<List<Bookmark>> GetBookmarksAsync(Guid userId, int page = 1, int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<Bookmark>();

                var response = await client.From<Bookmark>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var bookmarks = response.Models;

                // Load post or resource for each bookmark
                foreach (var bookmark in bookmarks)
                {
                    if (bookmark.PostId.HasValue)
                    {
                        var postResponse = await client.From<Post>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, bookmark.PostId.Value.ToString())
                            .Single();
                        bookmark.Post = postResponse;
                    }
                    else if (bookmark.ResourceId.HasValue)
                    {
                        var resourceResponse = await client.From<EducationalResource>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, bookmark.ResourceId.Value.ToString())
                            .Single();
                        bookmark.Resource = resourceResponse;
                    }
                }

                return bookmarks;
            }
            catch
            {
                return new List<Bookmark>();
            }
        }

        public async Task<bool> IsBookmarkedAsync(Guid userId, Guid? postId = null, Guid? resourceId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return false;

                var query = client.From<Bookmark>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString());

                if (postId.HasValue)
                    query = query.Filter("post_id", Postgrest.Constants.Operator.Equals, postId.Value.ToString());
                else if (resourceId.HasValue)
                    query = query.Filter("resource_id", Postgrest.Constants.Operator.Equals, resourceId.Value.ToString());

                var response = await query.Get();
                return response.Models.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool Success, string Error)> AddBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var bookmark = new Bookmark
                {
                    UserId = userId,
                    PostId = postId,
                    ResourceId = resourceId,
                    CreatedAt = DateTime.UtcNow
                };

                await client.From<Bookmark>().Insert(bookmark);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> RemoveBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                var query = client.From<Bookmark>()
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString());

                if (postId.HasValue)
                    query = query.Filter("post_id", Postgrest.Constants.Operator.Equals, postId.Value.ToString());
                else if (resourceId.HasValue)
                    query = query.Filter("resource_id", Postgrest.Constants.Operator.Equals, resourceId.Value.ToString());

                await query.Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> ToggleBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null)
        {
            var isBookmarked = await IsBookmarkedAsync(userId, postId, resourceId);

            if (isBookmarked)
                return await RemoveBookmarkAsync(userId, postId, resourceId);
            else
                return await AddBookmarkAsync(userId, postId, resourceId);
        }
    }
}

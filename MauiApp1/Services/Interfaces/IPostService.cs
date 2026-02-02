using MauiApp1.Models;

namespace MauiApp1.Services.Interfaces
{
    public interface IPostService
    {
        // CRUD Operations
        Task<(bool Success, string Error, List<Post> Data)> GetFeedAsync(
            Guid? institutionId = null,
            string? category = null,
            string? postType = null,
            int page = 1,
            int pageSize = 20);

        Task<(bool Success, string Error, Post? Data)> GetPostByIdAsync(Guid postId);
        Task<(bool Success, string Error, Post? Created)> CreatePostAsync(Post post);
        Task<(bool Success, string Error)> UpdatePostAsync(Post post);
        Task<(bool Success, string Error)> DeletePostAsync(Guid postId);

        // Search & Filter
        Task<List<Post>> SearchPostsAsync(string query, Guid? institutionId = null);
        Task<List<Post>> GetUserPostsAsync(Guid userId, int page = 1, int pageSize = 20);
        Task<List<Post>> GetPostsByTeacherAsync(Guid teacherId, int page = 1, int pageSize = 20);
        Task<List<Post>> GetPostsBySubjectAsync(Guid subjectId, int page = 1, int pageSize = 20);
        Task<List<Post>> GetPinnedPostsAsync(Guid? institutionId = null);

        // Interactions
        Task<bool> IncrementViewCountAsync(Guid postId);
        Task<bool> TogglePinAsync(Guid postId);
    }

    public interface ICommentService
    {
        Task<(bool Success, string Error, List<Comment> Data)> GetCommentsAsync(
            Guid postId,
            int page = 1,
            int pageSize = 50);

        Task<List<Comment>> GetRepliesAsync(Guid commentId);
        Task<(bool Success, string Error, Comment? Created)> CreateCommentAsync(Comment comment);
        Task<(bool Success, string Error)> UpdateCommentAsync(Comment comment);
        Task<(bool Success, string Error)> DeleteCommentAsync(Guid commentId);
    }

    public interface IReactionService
    {
        Task<Dictionary<string, int>> GetReactionCountsAsync(Guid? postId = null, Guid? commentId = null);
        Task<string?> GetUserReactionAsync(Guid userId, Guid? postId = null, Guid? commentId = null);
        Task<(bool Success, string Error)> AddReactionAsync(Guid userId, string reactionType, Guid? postId = null, Guid? commentId = null);
        Task<(bool Success, string Error)> RemoveReactionAsync(Guid userId, Guid? postId = null, Guid? commentId = null);
        Task<(bool Success, string Error)> ToggleReactionAsync(Guid userId, string reactionType, Guid? postId = null, Guid? commentId = null);
    }

    public interface ITeacherService
    {
        Task<(bool Success, string Error, List<Teacher> Data)> GetTeachersAsync(
            Guid? institutionId = null,
            string? department = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20);

        Task<(bool Success, string Error, Teacher? Data)> GetTeacherByIdAsync(Guid teacherId);
        Task<(bool Success, string Error, Teacher? Created)> CreateTeacherAsync(Teacher teacher);
        Task<(bool Success, string Error)> UpdateTeacherAsync(Teacher teacher);

        // Ratings
        Task<List<TeacherRating>> GetTeacherRatingsAsync(Guid teacherId, int page = 1, int pageSize = 20);
        Task<TeacherRating?> GetUserRatingAsync(Guid teacherId, Guid userId);
        Task<(bool Success, string Error)> AddOrUpdateRatingAsync(TeacherRating rating);
        Task<(bool Success, string Error)> DeleteRatingAsync(Guid ratingId);
    }

    public interface ISubjectService
    {
        Task<(bool Success, string Error, List<Subject> Data)> GetSubjectsAsync(
            Guid? institutionId = null,
            string? department = null,
            int? yearOfStudy = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20);

        Task<(bool Success, string Error, Subject? Data)> GetSubjectByIdAsync(Guid subjectId);
        Task<(bool Success, string Error, Subject? Created)> CreateSubjectAsync(Subject subject);
        Task<(bool Success, string Error)> UpdateSubjectAsync(Subject subject);
    }

    public interface IResourceService
    {
        Task<(bool Success, string Error, List<EducationalResource> Data)> GetResourcesAsync(
            Guid? institutionId = null,
            Guid? subjectId = null,
            string? resourceType = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20);

        Task<(bool Success, string Error, EducationalResource? Data)> GetResourceByIdAsync(Guid resourceId);
        Task<(bool Success, string Error, EducationalResource? Created)> CreateResourceAsync(EducationalResource resource);
        Task<(bool Success, string Error)> UpdateResourceAsync(EducationalResource resource);
        Task<(bool Success, string Error)> DeleteResourceAsync(Guid resourceId);
        Task<bool> IncrementDownloadCountAsync(Guid resourceId);
    }

    public interface INotificationService
    {
        Task<(bool Success, string Error, List<Notification> Data)> GetNotificationsAsync(
            Guid userId,
            int page = 1,
            int pageSize = 50);

        Task<int> GetUnreadCountAsync(Guid userId);
        Task<(bool Success, string Error)> MarkAsReadAsync(Guid notificationId);
        Task<(bool Success, string Error)> MarkAllAsReadAsync(Guid userId);
        Task<(bool Success, string Error)> DeleteNotificationAsync(Guid notificationId);
        Task<(bool Success, string Error)> CreateNotificationAsync(Notification notification);
    }

    public interface IBookmarkService
    {
        Task<List<Bookmark>> GetBookmarksAsync(Guid userId, int page = 1, int pageSize = 20);
        Task<bool> IsBookmarkedAsync(Guid userId, Guid? postId = null, Guid? resourceId = null);
        Task<(bool Success, string Error)> AddBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null);
        Task<(bool Success, string Error)> RemoveBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null);
        Task<(bool Success, string Error)> ToggleBookmarkAsync(Guid userId, Guid? postId = null, Guid? resourceId = null);
    }

    public interface IUserProfileService
    {
        Task<(bool Success, string Error, UserProfile? Data)> GetProfileAsync(Guid userId);
        Task<(bool Success, string Error, UserProfile? Created)> CreateProfileAsync(UserProfile profile);
        Task<(bool Success, string Error)> UpdateProfileAsync(UserProfile profile);
        Task<bool> IsFollowingAsync(Guid followerId, Guid followingId);
        Task<(bool Success, string Error)> FollowUserAsync(Guid followerId, Guid followingId);
        Task<(bool Success, string Error)> UnfollowUserAsync(Guid followerId, Guid followingId);
        Task<List<UserProfile>> GetFollowersAsync(Guid userId, int page = 1, int pageSize = 20);
        Task<List<UserProfile>> GetFollowingAsync(Guid userId, int page = 1, int pageSize = 20);
    }

    public interface IInstitutionService
    {
        Task<List<Institution>> GetAllInstitutionsAsync();
        Task<Institution?> GetInstitutionByIdAsync(Guid institutionId);
        Task<List<Institution>> SearchInstitutionsAsync(string query);
    }

    public interface IFileUploadService
    {
        Task<(bool Success, string Error, string? Url)> UploadAvatarAsync(Stream fileStream, string fileName);
        Task<(bool Success, string Error, string? Url)> UploadResourceAsync(Stream fileStream, string fileName, string mimeType, long fileSize);
        Task<(bool Success, string Error, string? Url)> UploadPostImageAsync(Stream fileStream, string fileName);
        Task<(bool Success, string Error)> DeleteFileAsync(string bucket, string path);
        Task<Stream?> DownloadFileAsync(string bucket, string path);
        bool IsValidFileType(string fileName);
        bool IsValidFileSize(long fileSize, bool isImage = false);
    }
}

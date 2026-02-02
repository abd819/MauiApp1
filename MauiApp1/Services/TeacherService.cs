using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly SupabaseService _supabase;

        public TeacherService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<Teacher> Data)> GetTeachersAsync(
            Guid? institutionId = null,
            string? department = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<Teacher>());

                var query = client.From<Teacher>()
                    .Order("average_rating", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1);

                if (institutionId.HasValue)
                    query = query.Filter("institution_id", Postgrest.Constants.Operator.Equals, institutionId.Value.ToString());

                if (!string.IsNullOrEmpty(department))
                    query = query.Filter("department", Postgrest.Constants.Operator.Equals, department);

                if (!string.IsNullOrEmpty(searchQuery))
                    query = query.Filter("full_name", Postgrest.Constants.Operator.ILike, $"%{searchQuery}%");

                var response = await query.Get();

                return (true, string.Empty, response.Models);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<Teacher>());
            }
        }

        public async Task<(bool Success, string Error, Teacher? Data)> GetTeacherByIdAsync(Guid teacherId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var response = await client.From<Teacher>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, teacherId.ToString())
                    .Single();

                if (response != null)
                {
                    // Load institution
                    if (response.InstitutionId != Guid.Empty)
                    {
                        var institutionResponse = await client.From<Institution>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, response.InstitutionId.ToString())
                            .Single();
                        response.Institution = institutionResponse;
                    }
                }

                return (true, string.Empty, response);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, Teacher? Created)> CreateTeacherAsync(Teacher teacher)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                teacher.CreatedAt = DateTime.UtcNow;
                teacher.UpdatedAt = DateTime.UtcNow;

                var response = await client.From<Teacher>().Insert(teacher);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdateTeacherAsync(Teacher teacher)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                teacher.UpdatedAt = DateTime.UtcNow;

                await client.From<Teacher>()
                    .Where(t => t.Id == teacher.Id)
                    .Update(teacher);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<List<TeacherRating>> GetTeacherRatingsAsync(Guid teacherId, int page = 1, int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return new List<TeacherRating>();

                var response = await client.From<TeacherRating>()
                    .Filter("teacher_id", Postgrest.Constants.Operator.Equals, teacherId.ToString())
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1)
                    .Get();

                var ratings = response.Models;

                // Load user info for non-anonymous ratings
                foreach (var rating in ratings.Where(r => !r.IsAnonymous))
                {
                    var userResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, rating.UserId.ToString())
                        .Single();
                    rating.User = userResponse;
                }

                return ratings;
            }
            catch
            {
                return new List<TeacherRating>();
            }
        }

        public async Task<TeacherRating?> GetUserRatingAsync(Guid teacherId, Guid userId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return null;

                var response = await client.From<TeacherRating>()
                    .Filter("teacher_id", Postgrest.Constants.Operator.Equals, teacherId.ToString())
                    .Filter("user_id", Postgrest.Constants.Operator.Equals, userId.ToString())
                    .Single();

                return response;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool Success, string Error)> AddOrUpdateRatingAsync(TeacherRating rating)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                // Check if rating already exists
                var existing = await GetUserRatingAsync(rating.TeacherId, rating.UserId);

                if (existing != null)
                {
                    // Update existing rating
                    existing.OverallRating = rating.OverallRating;
                    existing.TeachingQuality = rating.TeachingQuality;
                    existing.Accessibility = rating.Accessibility;
                    existing.GradingFairness = rating.GradingFairness;
                    existing.Review = rating.Review;
                    existing.SubjectName = rating.SubjectName;
                    existing.Semester = rating.Semester;
                    existing.AcademicYear = rating.AcademicYear;

                    await client.From<TeacherRating>()
                        .Where(r => r.Id == existing.Id)
                        .Update(existing);
                }
                else
                {
                    // Insert new rating
                    rating.CreatedAt = DateTime.UtcNow;
                    await client.From<TeacherRating>().Insert(rating);
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> DeleteRatingAsync(Guid ratingId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<TeacherRating>()
                    .Where(r => r.Id == ratingId)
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

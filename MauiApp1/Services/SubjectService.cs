using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly SupabaseService _supabase;

        public SubjectService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<Subject> Data)> GetSubjectsAsync(
            Guid? institutionId = null,
            string? department = null,
            int? yearOfStudy = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<Subject>());

                var query = client.From<Subject>()
                    .Order("name", Postgrest.Constants.Ordering.Ascending)
                    .Range((page - 1) * pageSize, page * pageSize - 1);

                if (institutionId.HasValue)
                    query = query.Filter("institution_id", Postgrest.Constants.Operator.Equals, institutionId.Value.ToString());

                if (!string.IsNullOrEmpty(department))
                    query = query.Filter("department", Postgrest.Constants.Operator.Equals, department);

                if (yearOfStudy.HasValue)
                    query = query.Filter("year_of_study", Postgrest.Constants.Operator.Equals, yearOfStudy.Value.ToString());

                if (!string.IsNullOrEmpty(searchQuery))
                    query = query.Filter("name", Postgrest.Constants.Operator.ILike, $"%{searchQuery}%");

                var response = await query.Get();

                return (true, string.Empty, response.Models);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<Subject>());
            }
        }

        public async Task<(bool Success, string Error, Subject? Data)> GetSubjectByIdAsync(Guid subjectId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var response = await client.From<Subject>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, subjectId.ToString())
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

        public async Task<(bool Success, string Error, Subject? Created)> CreateSubjectAsync(Subject subject)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                subject.CreatedAt = DateTime.UtcNow;
                subject.UpdatedAt = DateTime.UtcNow;

                var response = await client.From<Subject>().Insert(subject);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdateSubjectAsync(Subject subject)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                subject.UpdatedAt = DateTime.UtcNow;

                await client.From<Subject>()
                    .Where(s => s.Id == subject.Id)
                    .Update(subject);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}

using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.Services
{
    public class ResourceService : IResourceService
    {
        private readonly SupabaseService _supabase;

        public ResourceService(SupabaseService supabase)
        {
            _supabase = supabase;
        }

        public async Task<(bool Success, string Error, List<EducationalResource> Data)> GetResourcesAsync(
            Guid? institutionId = null,
            Guid? subjectId = null,
            string? resourceType = null,
            string? searchQuery = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", new List<EducationalResource>());

                var query = client.From<EducationalResource>()
                    .Filter("is_approved", Postgrest.Constants.Operator.Equals, "true")
                    .Order("created_at", Postgrest.Constants.Ordering.Descending)
                    .Range((page - 1) * pageSize, page * pageSize - 1);

                if (institutionId.HasValue)
                    query = query.Filter("institution_id", Postgrest.Constants.Operator.Equals, institutionId.Value.ToString());

                if (subjectId.HasValue)
                    query = query.Filter("subject_id", Postgrest.Constants.Operator.Equals, subjectId.Value.ToString());

                if (!string.IsNullOrEmpty(resourceType))
                    query = query.Filter("resource_type", Postgrest.Constants.Operator.Equals, resourceType);

                if (!string.IsNullOrEmpty(searchQuery))
                    query = query.Filter("title", Postgrest.Constants.Operator.ILike, $"%{searchQuery}%");

                var response = await query.Get();
                var resources = response.Models;

                // Load uploader info
                foreach (var resource in resources)
                {
                    var uploaderResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, resource.UserId.ToString())
                        .Single();
                    resource.Uploader = uploaderResponse;
                }

                return (true, string.Empty, resources);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<EducationalResource>());
            }
        }

        public async Task<(bool Success, string Error, EducationalResource? Data)> GetResourceByIdAsync(Guid resourceId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                var response = await client.From<EducationalResource>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, resourceId.ToString())
                    .Single();

                if (response != null)
                {
                    // Load uploader
                    var uploaderResponse = await client.From<UserProfile>()
                        .Filter("id", Postgrest.Constants.Operator.Equals, response.UserId.ToString())
                        .Single();
                    response.Uploader = uploaderResponse;

                    // Load subject if available
                    if (response.SubjectId.HasValue)
                    {
                        var subjectResponse = await client.From<Subject>()
                            .Filter("id", Postgrest.Constants.Operator.Equals, response.SubjectId.Value.ToString())
                            .Single();
                        response.Subject = subjectResponse;
                    }
                }

                return (true, string.Empty, response);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error, EducationalResource? Created)> CreateResourceAsync(EducationalResource resource)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase", null);

                resource.CreatedAt = DateTime.UtcNow;
                resource.UpdatedAt = DateTime.UtcNow;

                var response = await client.From<EducationalResource>().Insert(resource);
                var created = response.Models.FirstOrDefault();

                return (true, string.Empty, created);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task<(bool Success, string Error)> UpdateResourceAsync(EducationalResource resource)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                resource.UpdatedAt = DateTime.UtcNow;

                await client.From<EducationalResource>()
                    .Where(r => r.Id == resource.Id)
                    .Update(resource);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string Error)> DeleteResourceAsync(Guid resourceId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return (false, "Not connected to Supabase");

                await client.From<EducationalResource>()
                    .Where(r => r.Id == resourceId)
                    .Delete();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<bool> IncrementDownloadCountAsync(Guid resourceId)
        {
            try
            {
                var client = _supabase.Client;
                if (client == null)
                    return false;

                var resource = await client.From<EducationalResource>()
                    .Filter("id", Postgrest.Constants.Operator.Equals, resourceId.ToString())
                    .Single();

                if (resource == null)
                    return false;

                resource.DownloadCount++;
                await client.From<EducationalResource>()
                    .Where(r => r.Id == resourceId)
                    .Update(resource);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public interface IExperienceRepository
    {
        Task<IEnumerable<Experiencee>> GetAllExperiencesAsync();
        Task<Experiencee?> AddExperienceAsync(string experienceName);
    }
}

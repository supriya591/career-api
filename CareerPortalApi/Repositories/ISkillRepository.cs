using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public interface ISkillRepository
    {

        Task<IEnumerable<Skill>> GetAllSkillsAsync();
        Task<Skill?> AddSkillAsync(string skillName);
    }
}

using CareerPortalApi.Data;
using CareerPortalApi.Models;
using Dapper;
using System.Data;

namespace CareerPortalApi.Repositories
{
    public class SkillRepository : BaseRepository, ISkillRepository
    {
        public SkillRepository(DapperContext context, ILogger<SkillRepository> logger)
           : base(context, logger)
        {
        }

        public async Task<IEnumerable<Skill>> GetAllSkillsAsync()
        {
            return await QueryAsync<Skill>("S_GetSkills");
        }

        public async Task<Skill?> AddSkillAsync(string skillName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_SkillName", skillName, DbType.String, ParameterDirection.Input, 100);

            return await QueryFirstOrDefaultAsync<Skill>("S_InsSkills", parameters);
        }
    }
}

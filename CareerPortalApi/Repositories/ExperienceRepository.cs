using CareerPortalApi.Data;
using CareerPortalApi.Models;
using Dapper;
using System.Data;

namespace CareerPortalApi.Repositories
{
    public class ExperienceRepository : BaseRepository, IExperienceRepository
    {
        public ExperienceRepository(DapperContext context, ILogger<ExperienceRepository> logger) : base(context, logger) { }

        public async Task<IEnumerable<Experiencee>> GetAllExperiencesAsync()
        {
            return await QueryAsync<Experiencee>("S_GetExperience");
        }

        public async Task<Experiencee?> AddExperienceAsync(string experienceName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_Experience", experienceName, DbType.String, ParameterDirection.Input, 50);

            // S_InsExperience returns the newly inserted record, so QueryFirstOrDefaultAsync is appropriate
            return await QueryFirstOrDefaultAsync<Experiencee>("S_InsExperience", parameters);
        }
    }
}

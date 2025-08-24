using CareerPortalApi.Data;
using CareerPortalApi.Models;
using CareerPortalApi.DTOs;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CareerPortalApi.Repositories
{
    public class CareerRepository : BaseRepository, ICareerRepository
    {
        public CareerRepository(DapperContext context, ILogger<CareerRepository> logger)
            : base(context, logger)
        {
        }

        public async Task<IEnumerable<Career>> GetAllActiveCareersAsync()
        {
            return await QueryAsync<Career>("S_GetCareers");
        }

        public async Task<Career?> AddCareerAsync(CareerCreateDto careerDto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_JobTitle", careerDto.JobTitle, DbType.String, ParameterDirection.Input, 100);
            parameters.Add("@P_Description", careerDto.Description, DbType.String, ParameterDirection.Input, -1); // NVARCHAR(MAX)
            parameters.Add("@P_Experience_Id", careerDto.Experience_Id, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@P_Skill_Id", careerDto.Skill_Id, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@P_NoOfOpenings", careerDto.NoOfOpenings, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@P_EndDate", careerDto.EndDate, DbType.Date, ParameterDirection.Input);

            return await QueryFirstOrDefaultAsync<Career>("S_InsAdminCareer", parameters);
        }
    }
}

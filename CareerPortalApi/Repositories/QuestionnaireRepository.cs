// File: CareerPortalApi/Repositories/QuestionnaireRepository.cs

using CareerPortalApi.Data;
using CareerPortalApi.Models;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CareerPortalApi.Repositories
{
    public class QuestionnaireRepository : BaseRepository, IQuestionnaireRepository
    {
        public QuestionnaireRepository(DapperContext context, ILogger<QuestionnaireRepository> logger)
            : base(context, logger)
        {
        }

        public async Task<IEnumerable<Questionnaire>> GetAllQuestionnaireResponsesAsync()
        {
            return await QueryAsync<Questionnaire>("S_GetQuestionnaire");
        }

        public async Task<int> AddQuestionnaireResponseAsync(Questionnaire questionnaire)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@P_PhoneNo", questionnaire.PhoneNo, DbType.String, size: 15);
            parameters.Add("@P_Mail", questionnaire.Mail, DbType.String, size: 100);
            parameters.Add("@P_Questions", questionnaire.Questions, DbType.String, size: 2000);
            parameters.Add("@P_SubmissionDate", questionnaire.SubmissionDate ?? System.DateTime.UtcNow, DbType.DateTime);
            parameters.Add("@P_NewQId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await ExecuteAsync("S_InsQuestionnaire", parameters);

            return parameters.Get<int>("@P_NewQId"); // ✅ Returning the new ID
        }
    }
}

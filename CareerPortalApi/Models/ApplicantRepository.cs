using CareerPortalApi.Data;
using CareerPortalApi.Repositories;
using Dapper;
using System.Data;

namespace CareerPortalApi.Models
{
    public class ApplicantRepository : BaseRepository, IApplicantRepository
    {
        public ApplicantRepository(DapperContext context, ILogger<ApplicantRepository> logger)
            : base(context, logger)
        {
        }

        public async Task<IEnumerable<Applicant>> GetAllApplicationsAsync()
        {
            return await QueryAsync<Applicant>("S_GetApplyCareer");
        }

        public async Task<int> SubmitApplicationAsync(Applicant applicant)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@P_Job_Id", applicant.Job_Id, DbType.String, ParameterDirection.Input, 15);
            parameters.Add("@P_Name", applicant.Name, DbType.String, ParameterDirection.Input, 50);
            parameters.Add("@P_PhoneNo", applicant.PhoneNo, DbType.String, ParameterDirection.Input, 15);
            parameters.Add("@P_Email", applicant.Email, DbType.String, ParameterDirection.Input, 100);
            parameters.Add("@P_PrevOrg", applicant.PrevOrg, DbType.String, ParameterDirection.Input, 50);
            parameters.Add("@P_PrevOrgLocation", applicant.PrevOrgLocation, DbType.String, ParameterDirection.Input, 200);
            parameters.Add("@P_CurrentCTC", applicant.CurrentCTC, DbType.String, ParameterDirection.Input, 20);
            parameters.Add("@P_ExpectedCTC", applicant.ExpectedCTC, DbType.String, ParameterDirection.Input, 20);
            parameters.Add("@P_Reason", applicant.Reason, DbType.String, ParameterDirection.Input, 2000);
            parameters.Add("@P_Resume", applicant.Resume, DbType.Binary, ParameterDirection.Input, -1); // VARBINARY(MAX)
            parameters.Add("@P_CoverLetter", applicant.CoverLetter, DbType.Binary, ParameterDirection.Input, -1); // VARBINARY(MAX)
            parameters.Add("@P_TermsAndConditions", applicant.TermsAndConditions, DbType.Boolean, ParameterDirection.Input);

            // Assuming stored procedure returns the new applicant ID
            var newId = await QueryFirstOrDefaultAsync<int?>("S_InsApplyCareer", parameters);
            return newId ?? 0; // Return 0 if insertion fails or ID not returned
        }

    }
}

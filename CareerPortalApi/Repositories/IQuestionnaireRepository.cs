using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public interface IQuestionnaireRepository
    {
        Task<IEnumerable<Questionnaire>> GetAllQuestionnaireResponsesAsync();
        Task<int> AddQuestionnaireResponseAsync(Questionnaire questionnaire);
    }
}

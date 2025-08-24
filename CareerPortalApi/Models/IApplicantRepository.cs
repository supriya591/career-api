namespace CareerPortalApi.Models
{
    public interface IApplicantRepository
    {
        Task<IEnumerable<Applicant>> GetAllApplicationsAsync();
        Task<int> SubmitApplicationAsync(Applicant applicant);

    }
}

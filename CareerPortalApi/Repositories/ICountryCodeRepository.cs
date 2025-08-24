using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public interface ICountryCodeRepository
    {
        Task<IEnumerable<CountryCode>> GetAllCountryCodesAsync();
      
    }
}

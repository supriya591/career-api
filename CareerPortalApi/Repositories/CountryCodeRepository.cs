using CareerPortalApi.Data;
using CareerPortalApi.Models;

namespace CareerPortalApi.Repositories
{
    public class CountryCodeRepository : BaseRepository, ICountryCodeRepository
    {
        public CountryCodeRepository(DapperContext context, ILogger<CountryCodeRepository> logger)
          : base(context, logger)
        {
        }

       
        public async Task<IEnumerable<CountryCode>> GetAllCountryCodesAsync()
        {
            return await QueryAsync<CountryCode>("S_GetCountryCodes");
        }
    }
}

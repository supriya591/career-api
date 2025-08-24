using CareerPortalApi.Models;
using CareerPortalApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CareerPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryCodesController : ControllerBase
    {
        private readonly ICountryCodeRepository _countryCodeRepository;
        private readonly ILogger<CountryCodesController> _logger;

        public CountryCodesController(ICountryCodeRepository countryCodeRepository, ILogger<CountryCodesController> logger)
        {
            _countryCodeRepository = countryCodeRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all country codes.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CountryCode>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetCountryCodes()
        {
            try
            {
                var countryCodes = await _countryCodeRepository.GetAllCountryCodesAsync();
                return Ok(countryCodes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all country codes.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving country codes.");
            }
        }

    }
}

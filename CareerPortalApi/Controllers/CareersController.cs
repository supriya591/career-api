using CareerPortalApi.Models;
using CareerPortalApi.Repositories;
using CareerPortalApi.DTOs; // Important for DTO
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace CareerPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CareersController : ControllerBase
    {
        private readonly ICareerRepository _careerRepository;
        private readonly ILogger<CareersController> _logger;

        public CareersController(ICareerRepository careerRepository, ILogger<CareersController> logger)
        {
            _careerRepository = careerRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all active job listings.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Career>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetCareers()
        {
            try
            {
                var careers = await _careerRepository.GetAllActiveCareersAsync();
                return Ok(careers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all active job listings.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving job listings.");
            }
        }

        /// <summary>
        /// Creates a new job listing.
        /// </summary>
        /// <param name="careerDto">The job listing details. Requires existing Experience and Skill IDs.</param>
        /// <remarks>
        /// Sample request:
        ///
        /// POST /api/Careers
        /// {
        ///   "jobTitle": "Senior Software Engineer",
        ///   "description": "Develop high-performance systems...",
        ///   "experience_Id": 2, // Must exist in Tbl_Experience
        ///   "skill_Id": 2,      // Must exist in Tbl_Skills
        ///   "noOfOpenings": 3,
        ///   "endDate": "2025-12-31"
        /// }
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(typeof(Career), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> CreateCareer([FromBody] CareerCreateDto careerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newCareer = await _careerRepository.AddCareerAsync(careerDto);

                if (newCareer == null)
                {
                    // This could indicate an issue where the SP didn't return a record despite no error
                    return StatusCode((int)HttpStatusCode.InternalServerError, "Failed to create job listing. Database operation did not return a new record.");
                }

                // Return the newly created object with its ID and Job_Id (which is auto-generated)
                return CreatedAtAction(nameof(GetCareers), new { id = newCareer.Id }, newCareer);
            }
            catch (SqlException sqlEx)
            {
                // Error 547 is typically a foreign key constraint violation
                if (sqlEx.Number == 547)
                {
                    return BadRequest("Invalid Experience ID or Skill ID provided. Please ensure they exist in the database.");
                }

                _logger.LogError(sqlEx, "SQL error creating new job listing. Error Number: {ErrorNumber}", sqlEx.Number);
                return StatusCode((int)HttpStatusCode.InternalServerError, "A database error occurred while creating job listing.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new job listing.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}

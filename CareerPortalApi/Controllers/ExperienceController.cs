using CareerPortalApi.Models;
using CareerPortalApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace CareerPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExperienceController : ControllerBase
    {
        private readonly IExperienceRepository _experienceRepository;
        private readonly ILogger<ExperienceController> _logger;

        public ExperienceController(IExperienceRepository experienceRepository, ILogger<ExperienceController> logger)
        {
            _experienceRepository = experienceRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all experience entries.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Experiencee>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetExperience()
        {
            try
            {
                var experiences = await _experienceRepository.GetAllExperiencesAsync();
                return Ok(experiences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all experience entries.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving experiences.");
            }
        }

        /// <summary>
        /// Adds a new experience entry.
        /// </summary>
        /// <param name="experience">The experience name to add. (e.g., {\"experienceName\": \"Fresher\"})</param>
        [HttpPost]
        [ProducesResponseType(typeof(Experiencee), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddExperience([FromBody] Experiencee experience)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // The SP 'S_InsExperience' returns the newly inserted record on success.
                // If it raises an error (e.g., duplicate), it won't return a record.
                var newExperience = await _experienceRepository.AddExperienceAsync(experience.Experience);
                if (newExperience == null)
                {
                    // This scenario should ideally be caught by SqlException for RAISERROR
                    // but is a fallback for other non-specific insertion failures.
                    return StatusCode((int)HttpStatusCode.InternalServerError, "Experience entry could not be added. Unknown issue.");
                }
                return CreatedAtAction(nameof(GetExperience), new { id = newExperience.E_Id }, newExperience);
            }
            catch (SqlException sqlEx)
            {
                // SQL Server RAISERROR messages often come with error number 50000
                if (sqlEx.Number == 50000)
                {
                    return Conflict(sqlEx.Message); // Return the custom error message from the DB
                }
                _logger.LogError(sqlEx, "SQL error adding new experience entry. Error Number: {ErrorNumber}", sqlEx.Number);
                return StatusCode((int)HttpStatusCode.InternalServerError, "A database error occurred while adding experience.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new experience entry.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}

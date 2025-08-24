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
    public class SkillsController : ControllerBase
    {
        private readonly ISkillRepository _skillRepository;
        private readonly ILogger<SkillsController> _logger;

        public SkillsController(ISkillRepository skillRepository, ILogger<SkillsController> logger)
        {
            _skillRepository = skillRepository;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Skill>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetSkills()
        {
            try
            {
                var skills = await _skillRepository.GetAllSkillsAsync();
                return Ok(skills);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all skill entries.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving skills.");
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(Skill), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> AddSkill([FromBody] string skillName)
        {
            if (string.IsNullOrWhiteSpace(skillName))
            {
                return BadRequest("Skill name cannot be empty.");
            }

            try
            {
                var skill = await _skillRepository.AddSkillAsync(skillName);

                if (skill == null)
                {
                    return Conflict("Skill already exists or could not be added.");
                }

                return CreatedAtAction(nameof(GetSkills), new { id = skill.S_Id }, skill);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) // unique constraint violation
            {
                _logger.LogWarning(ex, "Duplicate skill entry attempted.");
                return Conflict("A skill with the same name already exists.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding a skill.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while adding the skill.");
            }
        }

    }
}

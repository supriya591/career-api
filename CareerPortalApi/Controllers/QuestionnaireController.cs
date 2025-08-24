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
    public class QuestionnaireController : ControllerBase
    {
        private readonly IQuestionnaireRepository _questionnaireRepository;
        private readonly ILogger<QuestionnaireController> _logger;

        public QuestionnaireController(IQuestionnaireRepository questionnaireRepository, ILogger<QuestionnaireController> logger)
        {
            _questionnaireRepository = questionnaireRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all questionnaire responses.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Questionnaire>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetQuestionnaire()
        {
            try
            {
                var responses = await _questionnaireRepository.GetAllQuestionnaireResponsesAsync();
                return Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all questionnaire responses.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving questionnaire responses.");
            }
        }

        /// <summary>
        /// Submits a new questionnaire response.
        /// </summary>
        /// <param name="questionnaire">The questionnaire response details.</param>
        /// <remarks>
        /// Sample request:
        ///
        /// POST /api/Questionnaire
        /// {
        ///   "phoneNo": "123-456-7890",
        ///   "mail": "user@example.com",
        ///   "questions": "What improvements would you suggest for the job application process?"
        /// }
        /// </remarks>
        [HttpPost]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> SubmitQuestionnaire([FromBody] Questionnaire questionnaire)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newQId = await _questionnaireRepository.AddQuestionnaireResponseAsync(questionnaire);
                if (newQId > 0)
                {
                    return StatusCode((int)HttpStatusCode.Created, new
                    {
                        message = "Questionnaire submitted successfully.",
                        q_Id = newQId
                    });
                }
                else
                {
                    return BadRequest("Failed to submit questionnaire. Please check provided data and try again, or contact support.");
                }
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL error submitting questionnaire. Number: {ErrorNumber}, Message: {Message}", sqlEx.Number, sqlEx.Message);
                return StatusCode(500, $"SQL Error {sqlEx.Number}: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting questionnaire.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred while submitting questionnaire.");
            }
        }


    }
}


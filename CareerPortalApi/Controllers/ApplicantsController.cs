using CareerPortalApi.DTOs;
using CareerPortalApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace CareerPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantsController : ControllerBase
    {
        private readonly IApplicantRepository _applicantRepository;
        private readonly ILogger<ApplicantsController> _logger;

        public ApplicantsController(IApplicantRepository applicantRepository, ILogger<ApplicantsController> logger)
        {
            _applicantRepository = applicantRepository;
            _logger = logger;
        }

        /// <summary>
        /// Fetches all job applications.
        /// </summary>
        /// <remarks>
        /// Note: Resume and Cover Letter binary data are NOT returned for performance reasons.
        /// A separate endpoint would be needed to download specific files by application ID.
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Applicant>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetApplicants()
        {
            try
            {
                var applicants = await _applicantRepository.GetAllApplicationsAsync();
                return Ok(applicants);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all applications.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving applications.");
            }
        }

        /// <summary>
        /// Submits a new job application. Supports resume and cover letter file uploads.
        /// </summary>
        /// <param name="applicantDto">The application details with files.</param>
        /// <remarks>
        /// This endpoint expects multipart/form-data.
        /// Ensure Job_Id corresponds to an existing career listing.
        /// </remarks>
        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> SubmitApplication([FromForm] ApplicantCreateDto applicantDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Convert IFormFile to byte[] for storage
                byte[] resumeBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await applicantDto.Resume.CopyToAsync(memoryStream);
                    resumeBytes = memoryStream.ToArray();
                }

                byte[]? coverLetterBytes = null;
                if (applicantDto.CoverLetter != null && applicantDto.CoverLetter.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await applicantDto.CoverLetter.CopyToAsync(memoryStream);
                        coverLetterBytes = memoryStream.ToArray();
                    }
                }

                var applicant = new Applicant
                {
                    Job_Id = applicantDto.Job_Id,
                    Name = applicantDto.Name,
                    PhoneNo = applicantDto.PhoneNo,
                    Email = applicantDto.Email,
                    PrevOrg = applicantDto.PrevOrg,
                    PrevOrgLocation = applicantDto.PrevOrgLocation,
                    CurrentCTC = applicantDto.CurrentCTC,
                    ExpectedCTC = applicantDto.ExpectedCTC,
                    Reason = applicantDto.Reason,
                    Resume = resumeBytes,
                    CoverLetter = coverLetterBytes,
                    TermsAndConditions = applicantDto.TermsAndConditions
                };

                var newAcId = await _applicantRepository.SubmitApplicationAsync(applicant);

                if (newAcId > 0)
                {
                    return StatusCode((int)HttpStatusCode.Created, new { message = "Application submitted successfully.", ac_Id = newAcId });
                }
                else
                {
                    return BadRequest("Failed to submit application. Possible reasons: Invalid Job ID, or database issue.");
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign Key Violation for Job_Id
                {
                    return BadRequest("Invalid Job ID provided. Please ensure the job exists.");
                }

                _logger.LogError(sqlEx, "SQL error submitting job application. Error Number: {ErrorNumber}", sqlEx.Number);
                return StatusCode((int)HttpStatusCode.InternalServerError, "A database error occurred while submitting your application.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting job application.");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An unexpected error occurred while submitting your application.");
            }
        }
    }
}

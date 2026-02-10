using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SmartHire.Application.DTO.ApplicationDto;
using SmartHire.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    /// <summary>
    /// API controller for managing job applications.
    /// Provides endpoints for submitting, retrieving, updating, and filtering applications.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;
        private readonly ILogger<ApplicationController> _logger;

        /// <summary>
        /// Initializes a new instance of the ApplicationController class.
        /// </summary>
        public ApplicationController(IApplicationService applicationService, ILogger<ApplicationController> logger)
        {
            _applicationService = applicationService;
            _logger = logger;
        }

        /// <summary>
        /// Submits a new job application.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SubmitApplication([FromBody] ApplicationCreateDto applicationCreateDto)
        {
            if (applicationCreateDto == null)
            {
                _logger.LogWarning("SubmitApplication called with null DTO");
                throw new ArgumentException("Application data is null.");
            }

            _logger.LogInformation("Submitting application for JobID: {JobID}, JobSeekerID: {JobSeekerID}",
                applicationCreateDto.JobID, applicationCreateDto.JobSeekerID);

            var submitted = await _applicationService.SubmitApplicationAsync(applicationCreateDto);
            if (submitted > 0)
            {
                _logger.LogInformation("Application submitted successfully");
                return Ok("Application submitted successfully");
            }
            return Conflict("Application already exists for this job seeker and job.");
        }

        /// <summary>
        /// Retrieves all applications submitted by a specific job seeker.
        /// </summary>
        [HttpGet("jobseeker/{jobSeekerId}")]
        public async Task<ActionResult<IEnumerable<ApplicationViewDto>>> GetApplicationsByJobSeeker(int jobSeekerId)
        {
            _logger.LogInformation("Fetching applications for JobSeekerID: {JobSeekerID}", jobSeekerId);

            var applications = await _applicationService.GetApplicationsByJobSeekerAsync(jobSeekerId);
            if (applications == null || !applications.Any())
            {
                _logger.LogWarning("No applications found for JobSeekerID: {JobSeekerID}", jobSeekerId);
                throw new KeyNotFoundException("No Application for the User");
            }

            return Ok(applications);
        }

        /// <summary>
        /// Retrieves all applications for a specific job posting.
        /// </summary>
        [HttpGet("job/{jobId}")]
        public async Task<ActionResult<IEnumerable<ApplicationViewDto>>> GetApplicationsByJob(int jobId)
        {
            _logger.LogInformation("Fetching applications for JobID: {JobID}", jobId);

            var applications = await _applicationService.GetApplicationsByJobIdAsync(jobId);
            if (applications == null || !applications.Any())
            {
                _logger.LogWarning("No applications found for JobID: {JobID}", jobId);
                throw new KeyNotFoundException("No Applications for this job");
            }

            return Ok(applications);
        }

        /// <summary>
        /// Retrieves a specific application by its ID.
        /// </summary>
        [HttpGet("{applicationId}")]
        public async Task<ActionResult<ApplicationViewDto>> GetApplicationById(int applicationId)
        {
            _logger.LogInformation("Fetching application by ID: {ApplicationID}", applicationId);

            var application = await _applicationService.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                _logger.LogWarning("Application not found with ID: {ApplicationID}", applicationId);
                throw new KeyNotFoundException("No Application with the given ID");
            }

            return Ok(application);
        }

        /// <summary>
        /// Updates the status of an existing application.
        /// </summary>
        [Authorize(Roles = "employer")]
        [HttpPut]
        public async Task<IActionResult> UpdateApplicationStatus([FromBody] ApplicationUpdateDto applicationUpdateDto)
        {
            if (applicationUpdateDto == null)
            {
                _logger.LogWarning("UpdateApplicationStatus called with null DTO");
                throw new ArgumentException("Application update data is null.");
            }

            _logger.LogInformation("Updating application status. ID: {ApplicationID}, New Status: {Status}",
                applicationUpdateDto.ApplicationID, applicationUpdateDto.Status);

            var updated = await _applicationService.UpdateApplicationStatusAsync(applicationUpdateDto);
            if (!updated)
            {
                _logger.LogWarning("Application not found with ID: {ApplicationID}", applicationUpdateDto.ApplicationID);
                throw new KeyNotFoundException($"Application with ID {applicationUpdateDto.ApplicationID} not found.");
            }

            _logger.LogInformation("Status updated successfully for ApplicationID: {ApplicationID}", applicationUpdateDto.ApplicationID);
            return Ok("Status is updated");
        }

        /// <summary>
        /// Filters and sorts applications for a specific job based on given criteria.
        /// </summary>
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<ApplicationViewDto>>> FilterAndSortApplications(
            [FromQuery] int jobId,
            [FromQuery] string sortBy,
            [FromQuery] string filterStatus)
        {
            _logger.LogInformation("Filtering and sorting applications. JobID: {JobID}, SortBy: {SortBy}, FilterStatus: {Status}",
                jobId, sortBy, filterStatus);

            var applications = await _applicationService.FilterAndSortApplicationsAsync(jobId, sortBy, filterStatus);
            if (applications == null || !applications.Any())
            {
                _logger.LogWarning("No applications found for JobID: {JobID} with SortBy: {SortBy} and FilterStatus: {Status}",
                    jobId, sortBy, filterStatus);
                throw new KeyNotFoundException("No applications found for the given criteria.");
            }
            return Ok(applications);
        }
    }
}

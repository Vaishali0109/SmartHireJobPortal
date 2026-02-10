using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartHire.Application.DTO.JobDto;
using SmartHire.Application.Interfaces;
using SmartHire.Application.Services;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    /// <summary>
    /// API controller for managing job postings and retrieval.
    /// Provides endpoints to search, view, create, update, and delete jobs.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        /// <summary>
        /// Initializes a new instance of the JobController class.
        /// </summary>
        public JobController(IJobService jobService)
        {
            this._jobService = jobService;
        }

        /// <summary>
        /// Retrieves a list of all jobs.
        /// </summary>
        [HttpGet("AllJobs")]
        public async Task<IActionResult> GetAllJobs()
        {
            var allJobs = await _jobService.GetAllJobsAsync();
            return Ok(allJobs);
        }

        /// <summary>
        /// Searches for jobs that match the provided keyword.
        /// </summary>
        [HttpGet("SearchJob/{searchWord}")]
        public async Task<IActionResult> GetJob(string searchWord)
        {
            var jobDataList = await _jobService.SearchJobAsync(searchWord);
            return Ok(jobDataList);
        }

        /// <summary>
        /// Retrieves jobs posted by a specific employer.
        /// </summary>
        [HttpGet("employer/postedJobs/{employerId}")]
        public async Task<IActionResult> PostedJobs(int employerId)
        {
            var jobs = await _jobService.PostedJobs(employerId);
            return Ok(jobs);
        }

        /// <summary>
        /// Retrieves a specific job by its unique identifier.
        /// </summary>
        [HttpGet("GetJobById/{jobId}")]
        public async Task<IActionResult> GetJobById(int jobId)
        {
            var jobData = await _jobService.GetJobByIdAsync(jobId);
            return Ok(jobData);
        }

        /// <summary>
        /// Adds a new job posting.
        /// </summary>
        [Authorize(Roles = "employer")]
        [HttpPost("AddJob")]
        public async Task<IActionResult> AddJob([FromBody] AddJobDto newJob)
        {
            await _jobService.AddJobAsync(newJob);
            return Ok("Job added Successfully");
        }

        /// <summary>
        /// Updates an existing job posting.
        /// </summary>
        [Authorize(Roles = "employer")]
        [HttpPut("UpdateJob/{jobId}")]
        public async Task<IActionResult> UpdateJob([FromBody] UpdateJobDTO updatejob, int jobId)
        {
            await _jobService.UpdateJobAsync(updatejob, jobId);
            return Ok("Updated successfully");
        }

        /// <summary>
        /// Deletes a job posting.
        /// </summary>
        [Authorize(Roles = "employer,admin")]
        [HttpDelete("DeleteJob/{jobId}")]
        public async Task<IActionResult> DeleteJob(int jobId)
        {
            await _jobService.DeleteJobAsync(jobId);
            return Ok("Deleted Successfully");
        }
    }
}

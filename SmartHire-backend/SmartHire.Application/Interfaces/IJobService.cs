using SmartHire.Application.DTO.JobDto;
using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    // Interface for job-related business logic operations
    public interface IJobService
    {
        // Retrieves all available job listings
        Task<IEnumerable<JobDTO>> GetAllJobsAsync();

        // Retrieves a specific job by its unique ID
        Task<JobDTO> GetJobByIdAsync(int jobId);

        // Retrieves all jobs posted by a specific employer
        Task<IEnumerable<JobDTO>> PostedJobs(int employerId);

        // Adds a new job posting to the system
        Task AddJobAsync(AddJobDto newJob);

        // Deletes a job posting by its ID
        Task DeleteJobAsync(int jobId);

        // Updates specific fields (like status/expiry) of an existing job
        Task UpdateJobAsync(UpdateJobDTO updateJob, int jobId);

        // Searches for jobs based on a keyword match in title, description, etc.
        Task<IEnumerable<JobDTO>> SearchJobAsync(string searchWord);
    }
}

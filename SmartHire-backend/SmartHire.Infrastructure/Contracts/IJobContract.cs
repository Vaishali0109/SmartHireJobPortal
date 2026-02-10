using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SmartHire.Domain.Entities;

namespace SmartHire.Infrastructure.Contracts
{
    // Interface for data access operations related to Job entity (Repository layer)
    public interface IJobContract
    {
        // Retrieves all job entities from the data source
        Task<IEnumerable<Job>> GetAllJobsAsync();

        // Retrieves a specific job entity by its ID
        Task<Job> GetJobByIdAsync(int jobId);

        // Retreives the jobs posted by an employer

        Task<IEnumerable<Job>> PostedJobs(int employerId);

        // Adds a new job entity to the data source
        Task<bool> AddJobAsync(Job newJob);

        // Deletes a job entity from the data source by its ID
        Task<bool> DeleteJobAsync(int jobId);

        // Updates an existing job entity with new values
        Task<bool> UpdateJobAsync(Job updateJob);

        // Searches jobs based on a keyword in title, description, etc.
        Task<IEnumerable<Job>> SearchJobAsync(string SearchWord);
    }
}

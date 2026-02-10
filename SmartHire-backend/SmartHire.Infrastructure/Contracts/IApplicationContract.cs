using SmartHire.Domain.Entities; 
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Contracts
{
    // This interface defines the contract for managing job applications in the system
    public interface IApplicationContract
    {
        // Submits a new job application and returns the generated ApplicationID
        Task<int> SubmitApplicationAsync(Application application);

        // Retrieves all applications submitted by a specific job seeker
        Task<IEnumerable<Application>> GetApplicationsByJobSeekerAsync(int jobSeekerId);

        // Retrieves all applications submitted for a specific job
        Task<IEnumerable<Application>> GetApplicationsByJobIdAsync(int jobId);

        // Gets details of a specific application by its ID
        Task<Application> GetApplicationByIdAsync(int applicationId);

        // Updates an existing application (e.g., status change) and returns success status
        Task<bool> UpdateApplicationAsync(Application application);

        // Filters applications for a job by status and sorts them (e.g., by date or name)
        Task<IEnumerable<Application>> FilterAndSortApplicationsAsync(int jobId, string sortBy, string filterStatus);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for managing job applications in the SmartHire system.
    /// Implements <see cref="IApplicationContract"/>.
    /// </summary>
    public class ApplicationRepository : IApplicationContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<ApplicationRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationRepository"/> class.
        /// </summary>
        /// <param name="context">The SmartHire database context.</param>
        /// <param name="logger">Logger for diagnostic messages.</param>
        public ApplicationRepository(SmartHireDbContext context, ILogger<ApplicationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Submits a new application to the database.
        /// </summary>
        /// <param name="application">The application entity to submit.</param>
        /// <returns>The generated ApplicationID if successful; otherwise, 0.</returns>
        public async Task<int> SubmitApplicationAsync(Application application)
        {
            try
            {
                _logger.LogInformation(
                    "Submitting new application for JobSeekerID: {JobSeekerID}, JobID: {JobID}",
                    application.JobSeekerID, application.JobID
                );
                var existingApplication = await _context.Applications
                    .FirstOrDefaultAsync(a => a.JobSeekerID == application.JobSeekerID && a.JobID == application.JobID);
                if (existingApplication == null)
                {
                    _context.Applications.Add(application);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Application submitted successfully with ApplicationID: {ApplicationID}",
                    application.ApplicationID
                    );
                    return application.ApplicationID;
                }
                else
                {
                    _logger.LogWarning( "Application already exists for JobSeekerID: {JobSeekerID}, JobID: {JobID}",
                    application.JobSeekerID, application.JobID);
                    return 0; // Application already exists
                }

                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while submitting application.");
                return 0;
            }
           
        }

        /// <summary>
        /// Retrieves all applications submitted by a specific job seeker.
        /// </summary>
        /// <param name="jobSeekerId">The job seeker ID.</param>
        /// <returns>A collection of <see cref="Application"/> entities.</returns>
        public async Task<IEnumerable<Application>> GetApplicationsByJobSeekerAsync(int jobSeekerId)
        {
            try
            {
                _logger.LogInformation("Retrieving applications for JobSeekerID: {JobSeekerID}", jobSeekerId);

                return await _context.Applications
                    .Include(a => a.Job)
                    .Include(a => a.JobSeeker).ThenInclude(js => js.User)
                    .Where(a => a.JobSeekerID == jobSeekerId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving applications for JobSeekerID: {JobSeekerID}", jobSeekerId);
                return new List<Application>();
            }
        }

        /// <summary>
        /// Retrieves all applications for a specific job.
        /// </summary>
        /// <param name="jobId">The job ID.</param>
        /// <returns>A collection of <see cref="Application"/> entities.</returns>
        public async Task<IEnumerable<Application>> GetApplicationsByJobIdAsync(int jobId)
        {
            try
            {
                _logger.LogInformation("Retrieving applications for JobID: {JobID}", jobId);

                return await _context.Applications
                    .Where(a => a.JobID == jobId)
                    .Include(a => a.Job)
                    .Include(a => a.JobSeeker).ThenInclude(js => js.User)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving applications for JobID: {JobID}", jobId);
                return new List<Application>();
            }
        }

        /// <summary>
        /// Retrieves a single application by its ID.
        /// </summary>
        /// <param name="applicationId">The application ID.</param>
        /// <returns>The <see cref="Application"/> entity if found; otherwise, null.</returns>
        public async Task<Application?> GetApplicationByIdAsync(int applicationId)
        {
            try
            {
                _logger.LogInformation("Retrieving application by ID: {ApplicationID}", applicationId);

                return await _context.Applications
                    .Include(a => a.Job)
                    .Include(a => a.JobSeeker).ThenInclude(js => js.User)
                    .FirstOrDefaultAsync(a => a.ApplicationID == applicationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving application ID: {ApplicationID}", applicationId);
                return null;
            }
        }

        /// <summary>
        /// Updates an existing application.
        /// </summary>
        /// <param name="application">The updated application entity.</param>
        /// <returns><c>true</c> if update was successful; otherwise, <c>false</c>.</returns>
        public async Task<bool> UpdateApplicationAsync(Application application)
        {
            try
            {
                _logger.LogInformation("Updating application ID: {ApplicationID}", application.ApplicationID);

                _context.Applications.Update(application);
                var updated = await _context.SaveChangesAsync();

                _logger.LogInformation("Update result: {UpdatedCount}", updated);
                return updated > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating application ID: {ApplicationID}", application.ApplicationID);
                return false;
            }
        }

        /// <summary>
        /// Filters and sorts applications by job ID and status.
        /// </summary>
        /// <param name="jobId">The job ID to filter by (0 for no filter).</param>
        /// <param name="sortBy">The sort criteria ("date", "status", or default).</param>
        /// <param name="filterStatus">The application status to filter by (null/empty for no filter).</param>
        /// <returns>A filtered and sorted collection of <see cref="Application"/> entities.</returns>
        public async Task<IEnumerable<Application>> FilterAndSortApplicationsAsync(int jobId, string sortBy, string filterStatus)
        {
            try
            {
                _logger.LogInformation(
                    "Filtering and sorting applications | JobID: {JobID}, SortBy: {SortBy}, FilterStatus: {FilterStatus}",
                    jobId, sortBy, filterStatus
                );

                var query = _context.Applications.AsQueryable();

                if (jobId > 0)
                    query = query.Where(a => a.JobID == jobId);

                if (!string.IsNullOrEmpty(filterStatus))
                    query = query.Where(a => a.Status == filterStatus);

                query = sortBy?.ToLower() switch
                {
                    "date" => query.OrderByDescending(a => a.AppliedOn),
                    "status" => query.OrderBy(a => a.Status),
                    _ => query.OrderBy(a => a.ApplicationID),
                };

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while filtering/sorting applications");
                return new List<Application>();
            }
        }
    }
}

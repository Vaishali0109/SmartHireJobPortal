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
    /// Repository for performing operations on the Job entity.
    /// Implements the IJobContract interface.
    /// </summary>
    public class JobRepository : IJobContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<JobRepository> _logger;

        public JobRepository(SmartHireDbContext context, ILogger<JobRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new job to the database.
        /// </summary>
        public async Task<bool> AddJobAsync(Job newJob)
        {
            try
            {
                await _context.Jobs.AddAsync(newJob);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new job.");
                return false;
            }
        }

        /// <summary>
        /// Deletes a job by its ID.
        /// </summary>
        public async Task<bool> DeleteJobAsync(int jobId)
        {
            try
            {
                var selectedJob = await _context.Jobs.FindAsync(jobId);
                if (selectedJob != null)
                {
                    _context.Jobs.Remove(selectedJob);
                    await _context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting job with ID {JobId}", jobId);
                return false;
            }
        }

        /// <summary>
        /// Retrieves all jobs that have not expired.
        /// </summary>
        public async Task<IEnumerable<Job>> GetAllJobsAsync()
        {
            try
            {
                return await _context.Jobs
                    .Include(j => j.Employer)
                        .ThenInclude(e => e.User)
                        .Include(a => a.Applications)
                    .Where(j => j.ExpiryDate >= DateTime.Now)
                    .OrderBy(j => j.ExpiryDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all jobs.");
                return Enumerable.Empty<Job>();
            }
        }

        /// <summary>
        /// Retrieves all jobs posted by a specific employer.
        /// </summary>
        public async Task<IEnumerable<Job>> PostedJobs(int employerId)
        {
            try
            {
                return await _context.Jobs
                    .Include(j => j.Employer)
                    .ThenInclude(e => e.User)
                    .Include(a=>a.Applications)
                    .Where(i => i.EmployerID == employerId)
                    .ToArrayAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving posted jobs for EmployerID {EmployerId}", employerId);
                return Enumerable.Empty<Job>();
            }
        }

        /// <summary>
        /// Retrieves a job by its ID.
        /// </summary>
        public async Task<Job?> GetJobByIdAsync(int jobId)
        {
            try
            {
                return await _context.Jobs
                    .Include(j => j.Employer)
                    .ThenInclude(e => e.User)
                    .FirstOrDefaultAsync(j => j.JobID == jobId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving job with ID {JobId}", jobId);
                return null;
            }
        }

        /// <summary>
        /// Searches for jobs containing the specified keyword.
        /// </summary>
        public async Task<IEnumerable<Job>> SearchJobAsync(string searchWord)
        {
            try
            {
                var allJobs = await _context.Jobs
                    .Include(j => j.Employer)
                    .ToListAsync();

                return allJobs.Where(j =>
                {
                    var combined = $"{j.JobID} {j.Title} {j.Description} {j.CompanyLocation} {j.CTC} {j.Category} {j.Employer?.CompanyName}";
                    return combined.IndexOf(searchWord, StringComparison.OrdinalIgnoreCase) >= 0;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching jobs with keyword '{SearchWord}'", searchWord);
                return Enumerable.Empty<Job>();
            }
        }

        /// <summary>
        /// Updates an existing job in the database.
        /// </summary>
        public async Task<bool> UpdateJobAsync(Job updateJob)
        {
            try
            {
                _context.Jobs.Update(updateJob);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating job with ID {JobId}", updateJob.JobID);
                return false;
            }
        }
    }
}

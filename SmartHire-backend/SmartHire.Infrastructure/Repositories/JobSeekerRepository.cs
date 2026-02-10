using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using System;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Repositories
{
    /// <summary>
    /// Repository class for performing operations on the JobSeeker entity.
    /// Implements the IJobSeekerContract interface.
    /// </summary>
    public class JobSeekerRepository : IJobSeekerContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<JobSeekerRepository> _logger;

        public JobSeekerRepository(SmartHireDbContext context, ILogger<JobSeekerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new job seeker to the database.
        /// </summary>
        public async Task<bool> AddJobSeekerAsync(JobSeeker jobSeeker)
        {
            try
            {
                await _context.JobSeekers.AddAsync(jobSeeker);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding job seeker.");
                return false;
            }
        }

        /// <summary>
        /// Retrieves a job seeker by their user ID.
        /// </summary>
        public async Task<JobSeeker?> GetByUserIdAsync(int userId)
        {
            try
            {
                var jobSeeker = await _context.JobSeekers
                    .FirstOrDefaultAsync(j => j.JobSeekerID == userId);

                if (jobSeeker == null)
                {
                    _logger.LogInformation("No job seeker found with UserID {UserId}", userId);
                }

                return jobSeeker;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving job seeker with UserID {UserId}", userId);
                return null;
            }
        }

        /// <summary>
        /// Searches jobseeker by a keyword in multiple fields.
        /// </summary>
        public async Task<IEnumerable<JobSeeker>> SearchJobSeekersAsync(string searchWord)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchWord))
                    return Enumerable.Empty<JobSeeker>();

                searchWord = searchWord.ToLower();

                var jobseekers = await _context.JobSeekers
                    .Include(e => e.User)
                    .Include(j => j.Applications)
                    .Where(e =>
                        e.User.FullName.ToLower().Contains(searchWord) ||  
                        e.JobSeekerID.ToString().Contains(searchWord) ||
                        e.Experience.ToString().Contains(searchWord) ||
                        e.Skills.ToLower().Contains(searchWord) ||
                        e.Education.ToLower().Contains(searchWord) ||
                        e.User.Email.ToLower().Contains(searchWord)
                    )
                    .ToListAsync();

                return jobseekers.Any() ? jobseekers : Enumerable.Empty<JobSeeker>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching employers with term {SearchTerm}", searchWord);
                return Enumerable.Empty<JobSeeker>();
            }
        }

        /// <summary>
        /// Retrieves all employers, including related User and Job data.
        /// </summary>
        /// <returns>List of all employers</returns>
        public async Task<IEnumerable<JobSeeker>> GetAllJobSeekersAsync(
        string? skillFilter = null,
        int? minExperience = null
    )
            {
                var query = _context.JobSeekers
                    .Include(u => u.User)
                    .Include(js => js.Applications)
                        .ThenInclude(a => a.Job)
                    .Include(js => js.Resumes)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(skillFilter))
                {
                    query = query.Where(js => js.Skills.Contains(skillFilter));
                }

                if (minExperience.HasValue)
                {
                    query = query.Where(js => js.Experience >= minExperience.Value);
                }

                return await query.ToListAsync();
            }



        /// Updates an existing job seeker in the database.
        /// </summary>
        public async Task<bool> UpdateAsync(JobSeeker jobSeeker)
        {
            try
            {
                _context.JobSeekers.Update(jobSeeker);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating job seeker with ID {JobSeekerId}", jobSeeker.JobSeekerID);
                return false;
            }
        }
    }
}

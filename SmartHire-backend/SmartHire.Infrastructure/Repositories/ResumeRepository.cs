using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Repositories
{
    /// <summary>
    /// Repository class for performing CRUD operations on Resume entities.
    /// Implements the IResumeContract interface.
    /// </summary>
    public class ResumeRepository : IResumeContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<ResumeRepository> _logger;

        public ResumeRepository(SmartHireDbContext context, ILogger<ResumeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new resume to the database.
        /// </summary>
        public async Task<Resume> AddResumeAsync(Resume resume)
        {
            try
            {
                await _context.Resumes.AddAsync(resume);
                await _context.SaveChangesAsync();
                return resume;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding resume.");
                return null; // Return null instead of throwing to avoid 500
            }
        }

        /// <summary>
        /// Deletes a resume from the database by its ID.
        /// </summary>
        public async Task<bool> DeleteResumeAsync(int resumeId)
        {
            try
            {
                var resume = await _context.Resumes.FindAsync(resumeId);
                if (resume == null)
                {
                    _logger.LogInformation("No resume found with ID {ResumeId}", resumeId);
                    return false;
                }

                _context.Resumes.Remove(resume);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting resume with ID {ResumeId}", resumeId);
                return false;
            }
        }

        /// <summary>
        /// Retrieves a resume by its ID, including associated user data.
        /// </summary>
        public async Task<Resume> GetResumeByIdAsync(int resumeId)
        {
            try
            {
                var resume = await _context.Resumes
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.ResumeID == resumeId);

                if (resume == null)
                {
                    _logger.LogInformation("No resume found with ID {ResumeId}", resumeId);
                    return null;
                }

                return resume;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving resume with ID {ResumeId}", resumeId);
                return null;
            }
        }

        /// <summary>
        /// get all resumes by user id
        /// </summary>  
        public async Task<IEnumerable<Resume>> GetResumesByUserIdAsync(int userId)
        {
            try
            {
                var resumes = await _context.Resumes
                    .Where(r => r.UserID == userId)
                    .OrderByDescending(r => r.UploadedOn)
                    .ToListAsync();
                return resumes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top resumes for user ID {UserId}", userId);
                return new List<Resume>();
            }
        }
    }
}

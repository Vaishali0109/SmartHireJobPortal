using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for performing CRUD operations and search on Employer entities.
    /// </summary>
    public class EmployerRepository : IEmployerContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<EmployerRepository> _logger;

        /// <summary>
        /// Initializes a new instance of EmployerRepository.
        /// </summary>
        public EmployerRepository(SmartHireDbContext context, ILogger<EmployerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new employer to the database.
        /// </summary>
        public async Task AddEmployerAsync(Employer employer)
        {
            try
            {
                _context.Employers.Add(employer);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employer");
            }
        }

        /// <summary>
        /// Deletes an employer by ID.
        /// </summary>
        public async Task DeleteEmployerAsync(int employerId)
        {
            try
            {
                var employer = await _context.Employers.FindAsync(employerId);
                if (employer != null)
                {
                    _context.Employers.Remove(employer);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    _logger.LogWarning("Employer with ID {EmployerId} not found", employerId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employer with ID {EmployerId}", employerId);
            }
        }

        /// <summary>
        /// Retrieves all employers with related user and jobs.
        /// </summary>
        public async Task<IEnumerable<Employer>> GetAllEmployersAsync()
        {
            try
            {
                return await _context.Employers
                    .Include(u => u.User)
                    .Include(e => e.Jobs)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all employers");
                return Enumerable.Empty<Employer>();
            }
        }

        /// <summary>
        /// Retrieves an employer by ID including related user, jobs, and applications.
        /// </summary>
        public async Task<Employer> GetEmployerByIdAsync(int employerId)
        {
            try
            {
                return await _context.Employers
                   .Include(u => u.User)
                   .Include(e => e.Jobs)
                   .ThenInclude(j => j.Applications)
                   .FirstOrDefaultAsync(e => e.EmployerID == employerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employer with ID {EmployerId}", employerId);
                return null;
            }
        }

        /// <summary>
        /// Searches employers by a keyword in multiple fields.
        /// </summary>
        public async Task<IEnumerable<Employer>> SearchEmployersAsync(string searchWord)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchWord))
                    return Enumerable.Empty<Employer>();

                searchWord = searchWord.ToLower();

                var employers = await _context.Employers
                    .Include(e => e.User)
                    .Include(j => j.Jobs)
                    .Where(e =>
                        e.EmployerID.ToString().Contains(searchWord) ||
                        e.CompanyName.ToLower().Contains(searchWord) ||
                        e.Industry.ToLower().Contains(searchWord) ||
                        e.User.FullName.ToLower().Contains(searchWord) ||
                        e.User.Email.ToLower().Contains(searchWord)
                    )
                    .ToListAsync();

                return employers.Any() ? employers : Enumerable.Empty<Employer>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching employers with term {SearchTerm}", searchWord);
                return Enumerable.Empty<Employer>();
            }
        }

        /// <summary>
        /// Updates an existing employer in the database.
        /// </summary>
        public async Task UpdateEmployerAsync(Employer employer)
        {
            try
            {
                _context.Employers.Update(employer);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employer with ID {EmployerId}", employer.EmployerID);
            }
        }
    }
}

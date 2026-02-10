using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.DataContext;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;

namespace SmartHire.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for performing CRUD operations and authentication logic for User entities.
    /// </summary>
    public class UserRepository : IUserContract
    {
        private readonly SmartHireDbContext _context;
        private readonly ILogger<UserRepository> _logger;

        /// <summary>
        /// Initializes a new instance of UserRepository.
        /// </summary>
        public UserRepository(SmartHireDbContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        public async Task AddUserAsync(User user)
        {
            try
            {
                // Hash the password before saving
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (IsUniqueConstraintViolation(ex))
                {
                    _logger.LogWarning("Attempted to add duplicate email {Email}", user.Email);
                }
                else
                {
                    _logger.LogError(ex, "Error adding user {Email}", user.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error adding user {Email}", user.Email);
            }
        }

        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        public async Task DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    _logger.LogWarning("User with ID {UserId} not found", userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID {UserId}", userId);
            }
        }

        /// <summary>
        /// Retrieves all users with their roles.
        /// </summary>
        public async Task<Object> GetUserStatsAsync()
        {
            try
            {
                var users= await _context.Users
                    .Include(u => u.Role)
                    .ToListAsync();

                var userCount = users.Count;
                var activeUsers = users.Count(u => u.IsActive);
                var approvedUsers = users.Count(u => u.IsAproved);
                var inactiveUsers = userCount - activeUsers;
                var unapprovedUsers = userCount - approvedUsers;
                var emoployerCount = users.Count(u => u.RoleID== "employer");
                var seekerCount = users.Count(u => u.RoleID == "seeker");
                var activeEmployerCount = users.Count(u => u.RoleID == "employer" && u.IsActive);
                var activeSeekerCount = users.Count(u => u.RoleID == "seeker" && u.IsActive);
                var inactiveEmployerCount = emoployerCount - activeEmployerCount;
                var inactiveSeekerCount = seekerCount - activeSeekerCount;
                var unapprovedEmployerCount = users.Count(u => u.RoleID == "employer" && !u.IsAproved);

                var stats = new
                {
                    TotalUsers = userCount,
                    ActiveUsers = activeUsers,
                    ApprovedUsers = approvedUsers,
                    InactiveUsers = inactiveUsers,
                    UnapprovedUsers = unapprovedUsers,
                    EmployerCount = emoployerCount,
                    SeekerCount = seekerCount,
                    ActiveEmployerCount = activeEmployerCount,
                    ActiveSeekerCount = activeSeekerCount,
                    InactiveEmployerCount = inactiveEmployerCount,
                    InactiveSeekerCount = inactiveSeekerCount,
                    UnapprovedEmployerCount = unapprovedEmployerCount
                };


                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving App Stats");
                return Enumerable.Empty<User>();
            }
        }

        /// <summary>
        /// Retrieves a user by email with their role.
        /// </summary>
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by email {Email}", email);
                return null;
            }
        }

        /// <summary>
        /// Retrieves a user by ID with their role.
        /// </summary>
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.UserID == userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by ID {UserId}", userId);
                return null;
            }
        }

        /// <summary>
        /// Resets the password for a user identified by email.
        /// </summary>
        public async Task PasswordResetAsync(string email)
        {
            try
            {
                var user = await GetUserByEmailAsync(email);
                if (user == null)
                {
                    _logger.LogWarning("Password reset requested for non-existent email {Email}", email);
                    return;
                }

                // Placeholder logic for password reset
                var password = "testing";
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                user.PasswordHash = hashedPassword;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for email {Email}", email);
            }
        }

        /// <summary>
        /// Updates an existing user in the database.
        /// </summary>
        public async Task UpdateUserAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID {UserId}", user.UserID);
            }
        }

        /// <summary>
        /// Validates user credentials and checks if the account is active and approved.
        /// </summary>
        public async Task<User?> ValidateUserCredentialsAsync(string email, string password)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    _logger.LogWarning("Invalid login attempt for {Email}", email);
                    throw new UnauthorizedAccessException("Invalid login attempt.");
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning("Inactive account login attempt for {Email}", email);
                    throw new UnauthorizedAccessException("Account is inactive. Contact Admin!");
                }

                if (!user.IsAproved)
                {
                    _logger.LogWarning("Unapproved account login attempt for {Email}", email);
                    throw new UnauthorizedAccessException("Account is not approved!");
                }

                return user;
            }
            catch (UnauthorizedAccessException)
            {
                throw; // Let middleware handle
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating credentials for {Email}", email);
                return null;
            }
        }


        /// <summary>
        /// Checks if a database update exception is caused by a unique constraint violation.
        /// </summary>
        private bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
            {
                return sqlEx.Number == 2627 || sqlEx.Number == 2601;
            }
            return false;
        }
    }
}

using SmartHire.Application.DTO.AdminDto;
using SmartHire.Application.DTO.ProfileDto;
using SmartHire.Application.Interfaces;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Services
{
    /// <summary>
    /// Provides admin-related operations including user management, role lookup, and employer information.
    /// </summary>
    public class AdminServices : IAdminService
    {
        private readonly IUserContract _userContract;
        private readonly IEmployerContract _repository;
        private readonly IJobSeekerContract _jobSeekerRepository;
        private readonly IJobContract _jobContract;


        /// <summary>
        /// Constructor to inject user and employer contracts.
        /// </summary>
        /// <param name="userContract">User contract for accessing user data.</param>
        /// <param name="repository">Employer contract for accessing employer data.</param>
        public AdminServices(IUserContract userContract, IEmployerContract repository, IJobSeekerContract jobSeekerRepository,IJobContract jobContract)
        {
            _userContract = userContract;
            _repository = repository;
            _jobSeekerRepository = jobSeekerRepository; 
            _jobContract = jobContract;
        }


        /// <summary>
        /// Searches for a user by email address.
        /// </summary>
        /// <param name="email">Email address of the user to search.</param>
        /// <returns>Profile information of the found user.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if user with given email is not found.</exception>
        public async Task<ProfileDto> SearchUserByEmailAsync(string email)
        {
            var user = await _userContract.GetUserByEmailAsync(email);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with email {email} not found.");
            }
            return new ProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                RoleID = user.RoleID,
                IsActive = user.IsActive
            };
        }

        /// <summary>
        /// Searches for a user by user ID.
        /// </summary>
        /// <param name="userId">ID of the user to search.</param>
        /// <returns>Profile details of the user.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if user with given ID is not found.</exception>
        public async Task<ProfileDto> SearchUserByIdAsync(int userId)
        {
            var user = await _userContract.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }
            return new ProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                RoleID = user.RoleID,
                IsActive = user.IsActive,
                IsAproved = user.IsAproved,
            };
        }

        /// <summary>
        /// Approves or rejects a user based on the provided approval information.
        /// </summary>
        /// <param name="approveUser">DTO containing user ID and approval status.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if the user is not found.</exception>
        public async Task ApproveUserAsync(ApproveUserDto approveUser)
        {
            var user = await _userContract.GetUserByIdAsync(approveUser.UserID);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {approveUser.UserID} not found.");
            }

            user.IsAproved = approveUser.IsApproved;
            await _userContract.UpdateUserAsync(user);
        }

        /// <summary>
        /// Activates or Deactivates  a user 
        /// </summary>
        public async Task ActivateUserAsync(ActivateUserDto activateUser)
        {
            var user = await _userContract.GetUserByIdAsync(activateUser.UserId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {activateUser.UserId} not found.");
            }

            // Update posted jobs' IsActive status for this user
            var jobs = await _jobContract.PostedJobs(user.UserID);
            foreach (var job in jobs)
            {
                job.IsActive = activateUser.IsActive;
                await _jobContract.UpdateJobAsync(job);
            }


            // Update the user's IsActive status
            user.IsActive = activateUser.IsActive;
            await _userContract.UpdateUserAsync(user);
        }



        /// <summary>
        /// Retrieves a list of all employers with basic profile information.
        /// </summary>
        /// <returns>List of employers including user and company details.</returns>
        public async Task<IEnumerable<AllEmployersDto>> GetAllEmployersAsync()
        {
            var employers = await _repository.GetAllEmployersAsync();
            return employers.Select(e => new AllEmployersDto
            {
                EmployerID = e.EmployerID,
                FullName = e.User?.FullName,
                Email = e.User?.Email,
                IsAproved = e.User.IsAproved,
                IsActive = e.User.IsActive,
                CompanyName = e.CompanyName,
                Designation = e.Designation,
                ContactNumber = e.ContactNumber,
                Industry = e.Industry,
                JobListing = e.Jobs?.Count ?? 0
            });
        }

        /// <summary>
        /// Filters employers based on a search keyword.
        /// </summary>
        /// <param name="searchWord">The keyword to search employers by.</param>
        /// <returns>List of employers matching the search criteria.</returns>
        /// <exception cref="InvalidOperationException">Thrown if no employers match the search.</exception>
        public async Task<IEnumerable<AllEmployersDto>> EmployerFilterAsync(string searchWord)
        {
            var employers = await _repository.SearchEmployersAsync(searchWord);
            employers = employers.Where(e => e.User != null).ToList();

            if (!employers.Any())
                return Enumerable.Empty<AllEmployersDto>();

            return employers.Select(e => new AllEmployersDto
            {
                EmployerID = e.EmployerID,
                FullName = e.User?.FullName,
                Email = e.User?.Email,
                IsAproved = e.User?.IsAproved ?? true,
                IsActive = e.User?.IsActive ?? true,
                CompanyName = e.CompanyName,
                Designation = e.Designation,
                ContactNumber = e.ContactNumber,
                Industry = e.Industry,
                JobListing = e.Jobs?.Count ?? 0,
                Website = e.Website,
                CreatedAt = e.User?.CreatedAt
            });
        }

        public async Task<IEnumerable<AllJobSeekersDto>> GetAllJobSeekersAsync(
            string? skillFilter = null,
            int? minExperience = null
        )
        {
            var jobSeekers = await _jobSeekerRepository
                .GetAllJobSeekersAsync(skillFilter, minExperience);
            return jobSeekers.Select(js => new AllJobSeekersDto
            {
                JobSeekerID = js.JobSeekerID,
                FullName = js.User.FullName,
                Email = js.User.Email,
                IsApproved = js.User.IsAproved,
                IsActive = js.User.IsActive,
                PhoneNumber = js.PhoneNumber,
                Gender = js.Gender,
                LinkedInURL = js.LinkedInURL,
                PortfolioURL = js.PortfolioURL,
                Experience = js.Experience,
                Skills = js.Skills,
                Education = js.Education,
                Address = js.Address,
                Bio = js.Bio
            });
        }


        /// <summary>
        /// This method retrieves a jobseekers profiles based on the provided search word.
        /// </summary>
        /// <param name="searchWord"></param>
        /// <returns></returns>

        public async Task<IEnumerable<AllJobSeekersDto>> JobSeekerFilterAsync(string searchWord)
        {
            var jobSeekers = await _jobSeekerRepository.SearchJobSeekersAsync(searchWord);
            jobSeekers = jobSeekers.Where(js => js.User != null).ToList();

            if (!jobSeekers.Any())
                return Enumerable.Empty<AllJobSeekersDto>();
            
            return jobSeekers.Select(js => new AllJobSeekersDto
            {
                JobSeekerID = js.JobSeekerID,
                FullName = js.User?.FullName,
                Email = js.User?.Email,
                IsApproved = js.User?.IsAproved ?? true,
                IsActive = js.User?.IsActive ?? true,
                PhoneNumber = js.PhoneNumber,
                Gender = js.Gender,
                Experience = js.Experience,
                Skills = js.Skills,
                Education = js.Education,
                Application = js.Applications?.Count ?? 0,
                CreatedAt = js.User?.CreatedAt,
                Address = js.Address,
            });
        }

        /// <summary>
        /// Application statistics including user counts and statuses.
        /// </summary>
        public async Task<Object> AppStatsAsync()
        {
            return await _userContract.GetUserStatsAsync();
        }



        /*
        /// <summary>
        /// Filters employers based on specific field and search term.
        /// </summary>
        /// <param name="field">Field to filter on (e.g., CompanyName, Industry).</param>
        /// <param name="searchTerm">Search value for the selected field.</param>
        /// <returns>Filtered list of employers.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no employers are found.</exception>
        public async Task<IEnumerable<AllEmployersDto>> EmployerFilterAsync(string field, string searchTerm)
        {
            var employers = await _repository.SearchEmployersAsync(field, searchTerm);
            employers = employers.Where(e => e.User != null).ToList();

            if (!employers.Any())
                throw new InvalidOperationException("No employers found matching the search criteria.");

            return employers.Select(e => new AllEmployersDto
            {
                EmployerID = e.EmployerID,
                FullName = e.User?.FullName,
                Email = e.User?.Email,
                IsAproved = e.User?.IsAproved ?? true,
                IsActive = e.User?.IsActive ?? true,
                CompanyName = e.CompanyName,
                Designation = e.Designation,
                ContactNumber = e.ContactNumber,
                Industry = e.Industry,
                JobListing = e.Jobs?.Count ?? 0
            });
        }
        */
    }
}

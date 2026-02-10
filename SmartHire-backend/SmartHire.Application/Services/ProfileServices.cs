using SmartHire.Application.DTO.ProfileDto;
using SmartHire.Application.Interfaces;
using SmartHire.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BCrypt.Net;

namespace SmartHire.Application.Services
{
    /// <summary>
    /// Service for managing profile-related operations for users, employers, and job seekers.
    /// </summary>
    public class ProfileServices : IProfileService
    {
        private readonly IUserContract _userContract;
        private readonly IEmployerContract _employerContract;
        private readonly IJobSeekerContract _jobSeekerContract;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileServices"/> class.
        /// </summary>
        /// <param name="userContract">Contract for user-related operations.</param>
        /// <param name="employerContract">Contract for employer-related operations.</param>
        /// <param name="jobSeekerContract">Contract for job seeker-related operations.</param>
        public ProfileServices(IUserContract userContract, IEmployerContract employerContract, IJobSeekerContract jobSeekerContract)
        {
            _userContract = userContract;
            _employerContract = employerContract;
            _jobSeekerContract = jobSeekerContract;
        }

        /// <summary>
        /// Changes the password for a user.
        /// </summary>
        /// <param name="changePasswordDto">DTO containing user ID, current password, and new password.</param>
        /// <returns>True if the password was changed successfully.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if the current password is incorrect or user is not found.</exception>
        public async Task<bool> ChangePasswordAsync(ChangePassword changePasswordDto)
        {
            var user = await _userContract.GetUserByIdAsync(changePasswordDto.UserID);
            if (user != null && BCrypt.Net.BCrypt.Verify(changePasswordDto.currentPassword, user.PasswordHash))
            {
                // Assuming PasswordHash is stored as a hashed value, we should verify it using BCrypt
                var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.newPassword);
                user.PasswordHash = newPasswordHash;
                await _userContract.UpdateUserAsync(user);
                return true;

            }
            else
            {
                throw new UnauthorizedAccessException("Current password is incorrect or user not found.");
            }
        }

        /// <summary>
        /// Deletes a user's profile after validating the password.
        /// </summary>
        /// <param name="userId">ID of the user to delete.</param>
        /// <param name="password">User's password for authentication.</param>
        /// <returns>True if deletion was successful.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if user is not found.</exception>
        /// <exception cref="UnauthorizedAccessException">Thrown if password is incorrect.</exception>
        public async Task<bool> DeleteProfileAsync(int userId, string password)
        {
            var user = await _userContract.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Incorrect password.");

            await _userContract.DeleteUserAsync(userId);
            return true;
        }

        /// <summary>
        /// Retrieves a user's profile information by user ID.
        /// </summary>
        /// <param name="userId">ID of the user.</param>
        /// <returns>The user's profile data.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if user is not found.</exception>
        public async Task<ProfileDto> GetProfileAsync(int userId)
        {
            var user = await _userContract.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            return new ProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                RoleID = user.RoleID,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsAproved = user.IsAproved
            };
        }

        /// <summary>
        /// Updates a user's profile with the provided fields.
        /// </summary>
        /// <param name="updateProfileDto">DTO containing updated user profile fields.</param>
        /// <returns>The updated profile DTO.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if user is not found.</exception>
        /// <exception cref="ArgumentException">Thrown if neither FullName nor Email is provided.</exception>
        public async Task<ProfileDto> UpdateProfileAsync(UpdateProfileDto updateProfileDto)
        {
            var user = await _userContract.GetUserByIdAsync(updateProfileDto.UserID);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {updateProfileDto.UserID} not found.");

            if (updateProfileDto.FullName == null && updateProfileDto.Email == null)
                throw new ArgumentException("At least one of FullName or Email must be provided for update.");

            if (updateProfileDto.FullName != null)
                user.FullName = updateProfileDto.FullName;

            if (updateProfileDto.Email != null)
                user.Email = updateProfileDto.Email;

            await _userContract.UpdateUserAsync(user);

            return new ProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                RoleID = user.RoleID,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsAproved = user.IsAproved
            };
        }

        /// <summary>
        /// Updates an employer's profile.
        /// </summary>
        /// <param name="updateEmployer">DTO containing updated employer data.</param>
        /// <returns>The updated employer profile DTO.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if employer or corresponding user is not found.</exception>
        public async Task<EmployerProfileDto> UpdateEmployerProfileAsync(UpdateEmployerDto updateEmployer)
        {
            var employer = await _employerContract.GetEmployerByIdAsync(updateEmployer.EmployerID);
            var user = await _userContract.GetUserByIdAsync(updateEmployer.EmployerID);

            if (employer == null || user == null)
                throw new KeyNotFoundException($"Employer with ID {updateEmployer.EmployerID} not found.");

            if (updateEmployer.Designation != null)
            {
                employer.Designation = updateEmployer.Designation;
            }
            if (updateEmployer.ContactNumber != null)
            {
                employer.ContactNumber = updateEmployer.ContactNumber;
            }
            if (updateEmployer.Industry != null)
            {
                employer.ContactNumber = updateEmployer.ContactNumber;
            }
            if (updateEmployer.FullName != null)
            {
                user.FullName = updateEmployer.FullName;
            }
            if (updateEmployer.Email != null)
            {
                user.Email = updateEmployer.Email;
            }

            await _userContract.UpdateUserAsync(user);
            await _employerContract.UpdateEmployerAsync(employer);

            return await GetEmployerProfileAsync(employer.EmployerID);
        }

        /// <summary>
        /// Retrieves an employer's profile by ID.
        /// </summary>
        /// <param name="employerId">Employer ID.</param>
        /// <returns>Employer profile DTO.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if employer is not found.</exception>
        public async Task<EmployerProfileDto> GetEmployerProfileAsync(int employerId)
        {
            var employer = await _employerContract.GetEmployerByIdAsync(employerId);
            if (employer == null)
                throw new KeyNotFoundException($"Employer with ID {employerId} not found.");

            return new EmployerProfileDto
            {
                EmployerID = employer.EmployerID,
                FullName = employer.User.FullName,
                Email = employer.User.Email,
                RoleID = employer.User.RoleID,
                CompanyName = employer.CompanyName,
                Website = employer.Website,
                Designation = employer.Designation,
                ContactNumber = employer.ContactNumber,
                Industry = employer.Industry,
                IsAproved = employer.User.IsAproved,
                CreatedAt = employer.User.CreatedAt,
                IsActive = employer.User.IsActive
            };
        }

        /// <summary>
        /// Retrieves a job seeker's complete profile by user ID.
        /// </summary>
        /// <param name="userId">User ID of the job seeker.</param>
        /// <returns>Job seeker profile DTO.</returns>
        /// <exception cref="Exception">Thrown if user or job seeker data is not found.</exception>
        public async Task<ViewJobSeekerProfileDto> GetJobSeekerProfileAsync(int userId)
        {
            var user = await _userContract.GetUserByIdAsync(userId);
            var jobSeeker = await _jobSeekerContract.GetByUserIdAsync(userId);

            if (user == null || jobSeeker == null)
                throw new Exception("User not found");

            return new ViewJobSeekerProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = jobSeeker.PhoneNumber,
                Gender = jobSeeker.Gender,
                LinkedInURL = jobSeeker.LinkedInURL,
                PortfolioURL = jobSeeker.PortfolioURL,
                Experience = jobSeeker.Experience,
                Skills = jobSeeker.Skills,
                Education = jobSeeker.Education,
                Address = jobSeeker.Address,
                Bio = jobSeeker.Bio
            };
        }

        /// <summary>
        /// Updates a job seeker's profile with the provided data.
        /// </summary>
        /// <param name="dto">DTO containing updated job seeker profile data.</param>
        /// <returns>Task representing the asynchronous operation.</returns>
        /// <exception cref="Exception">Thrown if user or job seeker is not found.</exception>
        public async Task UpdateJobSeekerProfileAsync(UpdateJobSeekerProfileDto dto)
        {
            var user = await _userContract.GetUserByIdAsync(dto.UserID);
            var jobSeeker = await _jobSeekerContract.GetByUserIdAsync(dto.UserID);

            if (user == null || jobSeeker == null)
                throw new Exception("User not found");

            if (!string.IsNullOrWhiteSpace(dto.FullName))
            {
                user.FullName = dto.FullName;
            }
            if(!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                jobSeeker.PhoneNumber = dto.PhoneNumber;
            }
            if(!string.IsNullOrWhiteSpace(dto.Gender))
            {
                jobSeeker.Gender = dto.Gender;
            }
            if (!string.IsNullOrWhiteSpace(dto.LinkedInURL))
            {
                jobSeeker.LinkedInURL = dto.LinkedInURL;
            }
            if (!string.IsNullOrWhiteSpace(dto.PortfolioURL))
            {
                jobSeeker.PortfolioURL = dto.PortfolioURL;
            }
            if (dto.Experience != null)
            {
                jobSeeker.Experience = dto.Experience ?? 0;
            }
            if(!string.IsNullOrWhiteSpace(dto.Skills))
            {
                jobSeeker.Skills = dto.Skills;
            }
            if (!string.IsNullOrWhiteSpace(dto.Education))
            {
                jobSeeker.Education = dto.Education;
            }
            if (!string.IsNullOrWhiteSpace(dto.Address))
            {
                jobSeeker.Address = dto.Address;
            }
            if (!string.IsNullOrWhiteSpace(dto.Bio))
            {
                jobSeeker.Bio = dto.Bio;
            }

            await _userContract.UpdateUserAsync(user);
            await _jobSeekerContract.UpdateAsync(jobSeeker);
        }
    }
}

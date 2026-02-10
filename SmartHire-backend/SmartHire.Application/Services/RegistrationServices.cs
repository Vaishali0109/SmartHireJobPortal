using SmartHire.Application.DTO.RegistrationDto;
using SmartHire.Application.Interfaces;
using SmartHire.Infrastructure.Contracts;
using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Services
{
    /// <summary>
    /// Service class handling registration logic for users, job seekers, and employers.
    /// Implements IRegistrationService.
    /// </summary>
    public class RegistrationServices : IRegistrationService
    {
        private readonly IUserContract _userContract;
        private readonly IJobSeekerContract _jobSeekerContract;
        private readonly IEmployerContract _employerContract;

        /// <summary>
        /// Constructor injecting contracts for user, job seeker, and employer repositories.
        /// </summary>
        public RegistrationServices(IUserContract userContract, IJobSeekerContract jobSeekerContract, IEmployerContract employerContract)
        {
            _userContract = userContract;
            _jobSeekerContract = jobSeekerContract;
            _employerContract = employerContract;
        }

        /// <summary>
        /// Registers a generic user without specific role-based details.
        /// </summary>
        /// <param name="registerUserDto">User registration DTO</param>
        public async Task RegisterUserAsync(RegisterUserDto registerUserDto)
        {
            var user = new User
            {
                FullName = registerUserDto.FullName,
                Email = registerUserDto.Email,
                PasswordHash = registerUserDto.Password, 
                RoleID = registerUserDto.RoleID,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsAproved = false // User approval needed for roles like employer
            };

            await _userContract.AddUserAsync(user);
        }

        /// <summary>
        /// Registers a job seeker including user account and extended job seeker profile.
        /// </summary>
        /// <param name="dto">Job seeker registration DTO</param>
        public async Task RegisterJobSeekerAsync(JobSeekerRegistrationDto dto)
        {
            // Ensure unique email
            var existingUser = await _userContract.GetUserByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("Email already exists");

            // Create user account
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password, 
                RoleID = "seeker", 
                IsAproved = true, // Seeker may be auto-approved
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _userContract.AddUserAsync(user); // Save user to get UserID

            // Create job seeker profile
            var jobSeeker = new JobSeeker
            {
                JobSeekerID = user.UserID,
                User = user,
                PhoneNumber = dto.PhoneNumber,
                Gender = dto.Gender,
                LinkedInURL = dto.LinkedInURL,
                PortfolioURL = dto.PortfolioURL,
                Experience = dto.Experience,
                Skills = dto.Skills,
                Education = dto.Education,
                Address = dto.Address,
                Bio = dto.Bio
            };

            await _jobSeekerContract.AddJobSeekerAsync(jobSeeker);
        }

        /// <summary>
        /// Registers an employer including user account and company profile.
        /// </summary>
        /// <param name="registerEmployerDto">Employer registration DTO</param>
        public async Task RegisterEmployerAsync(RegisterEmployerDto registerEmployerDto)
        {
            // Create user account
            var user = new User
            {
                FullName = registerEmployerDto.FullName,
                Email = registerEmployerDto.Email,
                PasswordHash = registerEmployerDto.Password, // Consider hashing
                RoleID = registerEmployerDto.RoleID,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsAproved = false // Admin approval likely required
            };

            await _userContract.AddUserAsync(user); // Generate UserID

            // Create employer profile
            var employer = new Employer
            {
                EmployerID = user.UserID,
                CompanyName = registerEmployerDto.CompanyName,
                Website = registerEmployerDto.Website,
                Designation = registerEmployerDto.Designation,
                ContactNumber = registerEmployerDto.ContactNumber,
                Industry = registerEmployerDto.Industry
            };

            await _employerContract.AddEmployerAsync(employer);
        }
    }
}

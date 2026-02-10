using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHire.Application.DTO.ProfileDto;
using SmartHire.Application.Interfaces;
using SmartHire.Domain.Entities;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    /// <summary>
    /// API controller for managing employer and job seeker profiles.
    /// Provides endpoints to view, update, change password, and delete profiles.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        /// <summary>
        /// Initializes a new instance of the ProfileController class.
        /// </summary>
        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        /// <summary>
        /// Retrieves an employer profile by user ID.
        /// </summary>
        [Authorize(Roles = "employer")]
        [HttpGet("employer/{userId}")]
        public async Task<IActionResult> GetEmployerProfileAsync(int userId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId.ToString() != userIdClaim)
            {
                return Unauthorized();
            }
            var employerProfile = await _profileService.GetEmployerProfileAsync(userId);
            return Ok(employerProfile);
        }

        /// <summary>
        /// Retrieves a job seeker profile by user ID.
        /// </summary>
        [Authorize(Roles = "seeker")]
        [HttpGet("jobseeker/{userId}")]
        public async Task<IActionResult> GetJobSeekerProfile(int userId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId.ToString() != userIdClaim)
            {
                return Unauthorized();
            }
            var profile = await _profileService.GetJobSeekerProfileAsync(userId);
            return Ok(profile);
        }

        /// <summary>
        /// Updates the profile details of a job seeker.
        /// </summary>
        [Authorize(Roles = "seeker")]
        [HttpPut("jobseeker/update")]
        public async Task<IActionResult> UpdateJobSeekerProfile([FromBody] UpdateJobSeekerProfileDto dto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid job seeker profile data.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (dto.UserID.ToString() != userIdClaim)
            {
                return Unauthorized();
            }

            await _profileService.UpdateJobSeekerProfileAsync(dto);
            return Ok(new { message = "Profile updated successfully" });
        }

        /// <summary>
        /// Updates the profile details of an employer.
        /// </summary>
        [Authorize(Roles = "employer")]
        [HttpPut("employer/update")]
        public async Task<IActionResult> UpdateEmployerProfileAsync([FromBody] UpdateEmployerDto updateEmployerDto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid employer profile data.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (updateEmployerDto.EmployerID.ToString() != userIdClaim)
            {
                return Unauthorized();
            }

            var updatedEmployerProfile = await _profileService.UpdateEmployerProfileAsync(updateEmployerDto);
            return Ok(updatedEmployerProfile);
        }

        /// <summary>
        /// Changes the password for the authenticated user.
        /// </summary>
        [Authorize(Roles = "admin,seeker,employer")]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePassword changePasswordDto)
        {
           
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid password change data.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (changePasswordDto.UserID.ToString() != userIdClaim)
            {
                return Unauthorized();
            }

            var result = await _profileService.ChangePasswordAsync(changePasswordDto);
            return Ok(new { message = "Password changed successfully" });
        }

        /// <summary>
        /// Deletes a user profile after verifying the password.
        /// </summary>
        [Authorize(Roles = "admin,seeker,employer")]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteProfileAsync([FromQuery] int userId, [FromQuery] string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password is required to delete profile.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId.ToString() != userIdClaim)
            {
                return Unauthorized();
            }

            var result = await _profileService.DeleteProfileAsync(userId, password);
            return Ok(new { message = "Profile deleted successfully" });
        }
    }
}

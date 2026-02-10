using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHire.Application.DTO.AdminDto;
using SmartHire.Application.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    /// <summary>
    /// API controller for admin operations including managing employers and approving users.
    /// Accessible only by users with the admin role.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")] // Only admin role can access this controller
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        /// <summary>
        /// Initializes a new instance of the AdminController class.
        /// </summary>
        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// Searches for a user by their unique ID.
        /// </summary>
        [HttpGet("search-by-id/{userId}")]
        public async Task<IActionResult> SearchByIdAsync(int userId)
        {
            var user = await _adminService.SearchUserByIdAsync(userId);
            return Ok(user);
        }

        /// <summary>
        /// Retrieves all registered employers.
        /// </summary>
        [HttpGet("employers")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var employers = await _adminService.GetAllEmployersAsync();
            return Ok(employers);
        }

        /// <summary>
        /// Filters employers based on a search term.
        /// </summary>
        [HttpGet("employer-filter")]
        public async Task<IActionResult> EmployerFilterAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ArgumentException("Search term cannot be empty.");

            var employers = await _adminService.EmployerFilterAsync(searchTerm);

            if (employers == null || !employers.Any())
                throw new KeyNotFoundException("No employers found matching the search criteria.");

            return Ok(employers);
        }

        ///<summary>
        ///Filters job seekers based on a search term.
        ///</summary>
        [HttpGet("jobseeker-filter")]
        public async Task<IActionResult> JobSeekerFilterAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ArgumentException("Search term cannot be empty.");
            var jobSeekers = await _adminService.JobSeekerFilterAsync(searchTerm);
            if (jobSeekers == null || !jobSeekers.Any())
                throw new KeyNotFoundException("No job seekers found matching the search criteria.");
            return Ok(jobSeekers);
        }

        /// <summary>
        /// Approves a user based on the provided approval data.
        /// </summary>
        [HttpPost("approve-user")]
        public async Task<IActionResult> ApproveUserAsync([FromBody] ApproveUserDto approveDto)
        {
            if (approveDto == null || approveDto.UserID <= 0)
                throw new ArgumentException("Invalid user data.");

            await _adminService.ApproveUserAsync(approveDto);
            return Ok("Approval Updated Successfully.");
        }


        [HttpGet("jobseekers")]
        public async Task<IActionResult> GetAllJobSeekers(
            [FromQuery] string? skillFilter,
            [FromQuery] int? minExperience
        )
        {
            var result = await _adminService.GetAllJobSeekersAsync(skillFilter, minExperience);
            return Ok(result);
        }

        ///<summary>
        ///Activate a user based on the provided activation data.
        ///</summary>
        [HttpPost("activate-user")]
        public async Task<IActionResult> ActivateUserAsync([FromBody] ActivateUserDto Activatedto)
        {
            if (Activatedto.UserId <= 0)
                throw new ArgumentException("Invalid user ID.");
            await _adminService.ActivateUserAsync(Activatedto);
            return Ok("Activation Updated Successfully.");
        }


        /// <summary>
        /// Asynchronously retrieves application statistics.
        /// </summary>
        [HttpGet("stats")]
        public async Task<IActionResult> AppStatsAsync()
        {
            var stats = await _adminService.AppStatsAsync();
            if (stats == null)
                throw new Exception("Failed to retrieve application statistics.");
            return Ok(stats);
        }

    }
}

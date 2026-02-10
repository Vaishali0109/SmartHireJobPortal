using Microsoft.AspNetCore.Mvc;
using SmartHire.Application.DTO.UserDto;
using SmartHire.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    /// <summary>
    /// API controller for handling user authentication.
    /// Provides endpoints for login, logout, and password reset.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        /// <summary>
        /// Initializes a new instance of the AuthenticationController class.
        /// </summary>
        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Authenticates a user and generates an access token.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid login data.");

            var token = await _authService.LoginAsync(loginDto.Email, loginDto.Password);

            if (token == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            return Ok(new
            {
                Message = "Login successful",
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(1) // Assuming token expiry is 1 hour
            });
        }

        /// <summary>
        /// Logs out the currently authenticated user.
        /// </summary>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await _authService.LogoutAsync();

            if (!result)
                throw new InvalidOperationException("Logout failed.");

            return Ok(new { Message = "Logout successful" });
        }

        /// <summary>
        /// Sends a password reset link to the user's email.
        /// </summary>
        [HttpPost("password-reset")]
        public async Task<IActionResult> PasswordReset([FromBody] string email)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required.");

            await _authService.PasswordResetAsync(email);
            return Ok(new { Message = "Password reset link sent to your email." });
        }
    }
}

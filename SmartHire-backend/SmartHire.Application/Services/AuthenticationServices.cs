using SmartHire.Application.DTO.UserDto;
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
    /// Service class responsible for user authentication operations such as login, logout, and password reset.
    /// </summary>
    public class AuthenticationServices : IAuthenticationService
    {
        private readonly IUserContract _userContract;
        private readonly IJwtService _jwtService;

        /// <summary>
        /// Constructor for injecting user and JWT service dependencies.
        /// </summary>
        /// <param name="userContract">Contract to interact with user data.</param>
        /// <param name="jwtService">Service for generating JWT tokens.</param>
        public AuthenticationServices(IUserContract userContract, IJwtService jwtService)
        {
            _userContract = userContract;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Authenticates a user with provided email and password.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>JWT token if login is successful.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown when credentials are invalid.</exception>
        public async Task<string> LoginAsync(string email, string password)
        {
            var user = await _userContract.ValidateUserCredentialsAsync(email, password);
            if (user != null)
            {
                // Generate JWT token on successful authentication
                var token = _jwtService.GenerateToken(user);
                return token;
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }
        }

        /// <summary>
        /// Handles logout logic.
        /// </summary>
        /// <returns>Boolean value indicating successful logout.</returns>
        public async Task<bool> LogoutAsync()
        {
            // Additional logout logic can be implemented (e.g., invalidate token)
            return await Task.FromResult(true);
        }

        /// <summary>
        /// Initiates password reset process for a user by email.
        /// </summary>
        /// <param name="email">The email address of the user requesting password reset.</param>
        public async Task PasswordResetAsync(string email)
        {
            await _userContract.PasswordResetAsync(email);
        }
    }
}

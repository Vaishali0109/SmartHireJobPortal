using SmartHire.Application.DTO.RegistrationDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    /// <summary>
    /// Provides methods for registering users, employers, and job seekers.
    /// </summary>
    public interface IRegistrationService
    {
        /// <summary>
        /// Registers a new general user in the system.
        /// </summary>
        /// <param name="registerUserDto">The data transfer object containing user registration details.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RegisterUserAsync(RegisterUserDto registerUserDto);

        /// <summary>
        /// Registers a new employer in the system.
        /// </summary>
        /// <param name="registerEmployerDto">The data transfer object containing employer registration details.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RegisterEmployerAsync(RegisterEmployerDto registerEmployerDto);

        /// <summary>
        /// Registers a new job seeker in the system.
        /// </summary>
        /// <param name="dto">The data transfer object containing job seeker registration details.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RegisterJobSeekerAsync(JobSeekerRegistrationDto dto);
    }
}

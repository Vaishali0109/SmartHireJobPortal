using SmartHire.Application.DTO.ProfileDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    /// <summary>
    /// Provides methods for managing user, employer, and job seeker profiles.
    /// </summary>
    public interface IProfileService
    {
        /// <summary>
        /// Retrieves the profile details of a user based on their user ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user's profile.</returns>
        Task<ProfileDto> GetProfileAsync(int userId);

        /// <summary>
        /// Updates the profile of a user.
        /// </summary>
        /// <param name="updateProfileDto">The updated profile data.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the updated profile.</returns>
        Task<ProfileDto> UpdateProfileAsync(UpdateProfileDto updateProfileDto);

        /// <summary>
        /// Changes the password of a user.
        /// </summary>
        /// <param name="changePasswordDto">The DTO containing current and new password details.</param>
        /// <returns>A task that represents the asynchronous operation. The task result indicates success or failure.</returns>
        Task<bool> ChangePasswordAsync(ChangePassword changePasswordDto);

        /// <summary>
        /// Deletes a user profile after verifying the provided password.
        /// </summary>
        /// <param name="userId">The ID of the user to delete.</param>
        /// <param name="password">The current password for verification.</param>
        /// <returns>A task that represents the asynchronous operation. The task result indicates success or failure.</returns>
        Task<bool> DeleteProfileAsync(int userId, string password);

        // Employer Profile Methods

        /// <summary>
        /// Retrieves the profile of an employer based on their employer ID.
        /// </summary>
        /// <param name="employerId">The unique identifier of the employer.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the employer's profile.</returns>
        Task<EmployerProfileDto> GetEmployerProfileAsync(int employerId);

        /// <summary>
        /// Updates the profile of an employer.
        /// </summary>
        /// <param name="updateEmployer">The updated employer profile data.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the updated employer profile.</returns>
        Task<EmployerProfileDto> UpdateEmployerProfileAsync(UpdateEmployerDto updateEmployer);

        // Job Seeker Profile Methods

        /// <summary>
        /// Retrieves the profile of a job seeker based on their user ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the job seeker.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the job seeker's profile.</returns>
        Task<ViewJobSeekerProfileDto> GetJobSeekerProfileAsync(int userId);

        /// <summary>
        /// Updates the profile of a job seeker.
        /// </summary>
        /// <param name="dto">The updated job seeker profile data.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateJobSeekerProfileAsync(UpdateJobSeekerProfileDto dto);
    }
}

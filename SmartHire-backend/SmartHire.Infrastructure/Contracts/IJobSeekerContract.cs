using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Contracts
{
    /// <summary>
    /// Defines the contract for operations related to JobSeeker entities.
    /// </summary>
    public interface IJobSeekerContract
    {
        /// <summary>
        /// Adds a new job seeker to the data source.
        /// </summary>
        /// <param name="jobSeeker">The <see cref="JobSeeker"/> entity to be added.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task<bool> AddJobSeekerAsync(JobSeeker jobSeeker);

        //void AttachUser(User user);

        /// <summary>
        /// Retrieves a job seeker by the associated user ID.
        /// </summary>
        /// <param name="userId">The user ID linked to the job seeker.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. 
        /// The task result contains the matching <see cref="JobSeeker"/>, or null if not found.
        /// </returns>
        Task<JobSeeker?> GetByUserIdAsync(int userId);

        /// <summary>
        /// Updates an existing job seeker entity in the data source.
        /// </summary>
        /// <param name="jobSeeker">The <see cref="JobSeeker"/> entity to update.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>

        /// <summary>
        /// This method retrieves a jobseekers profiles based on the provided search word.
        Task<IEnumerable<JobSeeker>> SearchJobSeekersAsync(string searchWord);

        Task<bool> UpdateAsync(JobSeeker jobSeeker);

        Task<IEnumerable<JobSeeker>> GetAllJobSeekersAsync(string? skillFilter = null, int? minExperience = null);


    }
}

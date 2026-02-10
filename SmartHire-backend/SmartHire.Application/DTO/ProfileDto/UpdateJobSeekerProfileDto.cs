using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ProfileDto
{
    /// <summary>
    /// Data Transfer Object for updating a job seeker's profile.
    /// </summary>
    public class UpdateJobSeekerProfileDto
    {
        /// <summary>
        /// Gets or sets the ID of the user associated with the job seeker.
        /// </summary>
        public int UserID { get; set; }

        // JobSeeker Fields

        /// <summary>
        /// Gets or sets the full name of the job seeker.
        /// </summary>
        public string? FullName { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the job seeker.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the gender of the job seeker.
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Gets or sets the LinkedIn profile URL of the job seeker.
        /// </summary>
        public string? LinkedInURL { get; set; }

        /// <summary>
        /// Gets or sets the portfolio URL of the job seeker.
        /// </summary>
        public string? PortfolioURL { get; set; }

        /// <summary>
        /// Gets or sets the total years of experience of the job seeker.
        /// </summary>
        public int? Experience { get; set; }

        /// <summary>
        /// Gets or sets the list of skills the job seeker possesses.
        /// </summary>
        public string? Skills { get; set; }

        /// <summary>
        /// Gets or sets the educational background of the job seeker.
        /// </summary>
        public string? Education { get; set; }

        /// <summary>
        /// Gets or sets the address of the job seeker.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets a short bio or summary about the job seeker.
        /// </summary>
        public string? Bio { get; set; }
    }
}

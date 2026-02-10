using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ProfileDto
{
    /// <summary>
    /// Data Transfer Object for viewing a job seeker's profile.
    /// </summary>
    public class ViewJobSeekerProfileDto
    {
        /// <summary>
        /// Gets or sets the unique ID of the user.
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// Gets or sets the full name of the job seeker.
        /// </summary>
        public string? FullName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the job seeker.
        /// </summary>
        public string? Email { get; set; }

        // JobSeeker fields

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
        /// Gets or sets the total years of professional experience of the job seeker.
        /// </summary>
        public int? Experience { get; set; }

        /// <summary>
        /// Gets or sets the skill set of the job seeker.
        /// </summary>
        public string? Skills { get; set; }

        /// <summary>
        /// Gets or sets the educational qualifications of the job seeker.
        /// </summary>
        public string? Education { get; set; }

        /// <summary>
        /// Gets or sets the residential address of the job seeker.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets a brief bio or summary about the job seeker.
        /// </summary>
        public string? Bio { get; set; }
    }
}

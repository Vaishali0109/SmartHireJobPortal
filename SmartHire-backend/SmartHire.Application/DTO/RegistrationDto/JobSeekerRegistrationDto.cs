using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.RegistrationDto
{
    /// <summary>
    /// Data Transfer Object for registering a new job seeker.
    /// </summary>
    public class JobSeekerRegistrationDto
    {
        /// <summary>
        /// Gets or sets the full name of the job seeker.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the job seeker.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the password for the job seeker’s account.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the job seeker.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the gender of the job seeker.
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Gets or sets the LinkedIn profile URL of the job seeker.
        /// </summary>
        public string LinkedInURL { get; set; }

        /// <summary>
        /// Gets or sets the portfolio URL of the job seeker.
        /// </summary>
        public string PortfolioURL { get; set; }

        /// <summary>
        /// Gets or sets the number of years of experience the job seeker has.
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// Gets or sets the skills of the job seeker.
        /// </summary>
        public string Skills { get; set; }

        /// <summary>
        /// Gets or sets the educational background of the job seeker.
        /// </summary>
        public string Education { get; set; }

        /// <summary>
        /// Gets or sets the residential address of the job seeker.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets a short biography of the job seeker.
        /// </summary>
        public string Bio { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SmartHire.Domain.Entities
{
    public class JobSeeker
    {
        // Represents a job seeker in the system, linked to a user account

        [Key,ForeignKey("User")]
        public int JobSeekerID { get; set; }

        // Contact information and personal details of the job seeker

        public string PhoneNumber { get; set; }

        //Represents the gender of the job seeker

        public string Gender { get; set; }

        // URLs for professional networking and portfolio showcasing

        public string LinkedInURL { get; set; }

        // URL to the job seeker's portfolio, if applicable

        public string PortfolioURL { get; set; }

        // Details about the job seeker's professional experience

        public int Experience { get; set; }

        // A list of skills possessed by the job seeker, typically in a comma-separated format

        public string Skills { get; set; }

        // Educational background of the job seeker, such as degrees or certifications

        public string Education { get; set; }

        // Location of the job seeker, which can be used for job matching

        public string Address { get; set; }

        // A brief biography or summary of the job seeker, highlighting their career goals and aspirations

        public string Bio { get; set; }

        // Navigation property linking to the user account associated with the job seeker

        public User User { get; set; }

        // Collection of applications made by the job seeker for various job postings

        public ICollection<Application> Applications { get; set; }
        
        public ICollection<Resume> Resumes { get; set; }
    }
}

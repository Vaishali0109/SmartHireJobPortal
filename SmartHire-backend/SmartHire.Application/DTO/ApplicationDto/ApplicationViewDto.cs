using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// This namespace contains DTOs related to job applications
namespace SmartHire.Application.DTO.ApplicationDto
{
    // This DTO is used to display application details in the frontend or API responses
    public class ApplicationViewDto
    {
        // Unique ID of the application
        public int ApplicationID { get; set; }

        // ID of the job the application is for
        public int JobID { get; set; }

        // Title of the job (e.g., "Software Developer")
        public string JobTitle { get; set; }

        // ID of the job seeker who applied
        public int JobSeekerID { get; set; }

        // Full name of the job seeker
        public string JobSeekerName { get; set; }

        // ID of the resume submitted for this application
        public int ResumeID { get; set; }

        // Status of the application (e.g., Pending, Accepted, Rejected)
        public string Status { get; set; }

        // Date and time when the application was submitted
        public DateTime AppliedOn { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// This namespace contains DTOs related to job applications
namespace SmartHire.Application.DTO.ApplicationDto
{
    // This class is used to update an existing job application
    public class ApplicationUpdateDto
    {
        // Unique ID of the application that needs to be updated
        public int ApplicationID { get; set; }

        //// ID of the job linked to this application
        //public int JobID { get; set; }

        //// ID of the job seeker who applied
        //public int JobSeekerID { get; set; }

        //// ID of the resume submitted with the application
        //public int ResumeID { get; set; }

        // Current status of the application (e.g., Pending, Reviewed, Accepted, Rejected)
        public string Status { get; set; }
    }
}

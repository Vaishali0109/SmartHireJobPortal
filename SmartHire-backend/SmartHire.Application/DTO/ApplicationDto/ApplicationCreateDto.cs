using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// This namespace contains Data Transfer Objects (DTOs) related to Applications
namespace SmartHire.Application.DTO.ApplicationDto
{
    // This class is used when a job seeker applies for a job
    public class ApplicationCreateDto
    {
        // ID of the job being applied for
        public int JobID { get; set; }

        // ID of the job seeker who is applying
        public int JobSeekerID { get; set; }

        // ID of the resume being submitted with the application
        public int ResumeID { get; set; }
    }
}

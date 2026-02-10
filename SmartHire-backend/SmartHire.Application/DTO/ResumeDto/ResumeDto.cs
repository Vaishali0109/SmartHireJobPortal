using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ResumeDto
{
    public class ResumeDto
    {
        // Represents a resume in the system, linked to a user account and containing details about the job seeker's application
        [Required]
        public int ResumeID { get; set; }

        // Foreign key linking the resume to the user who owns it
        [Required]
        public int UserID { get; set; }

        //Cover letter associated with the resume, which can be used to provide additional context or information to potential employers
        public string CoverLetter { get; set; }

        // File path where the resume is stored, which can be used to retrieve the document when needed
        public string FilePath { get; set; }

        //Uploaded on date and time, which indicates when the resume was submitted or created
        public DateTime UploadedOn { get; set; }
    }
}

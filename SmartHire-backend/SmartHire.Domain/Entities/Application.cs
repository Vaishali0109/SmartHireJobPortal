using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Domain.Entities
{
    public class Application
    {
        // Unique identifier for each application

        [Key]
        public int ApplicationID { get; set; }

        // Foreign keys linking the application to the job

        [ForeignKey(nameof(Job))]
        public int JobID { get; set; }

        // Navigation property to the job for which the application is made
        public Job Job { get; set; }

        // Foreign keys linking the application to the job seeker

        [ForeignKey(nameof(JobSeeker))]
        public int JobSeekerID { get; set; }

        // Navigation property to the job seeker who made the application
        public JobSeeker JobSeeker { get; set; }

        // Foreign keys linking the application to the resume

        [ForeignKey(nameof(Resume))]
        public int ResumeID { get; set; }

        // Navigation property to the resume submitted with the application

        public Resume Resume { get; set; }


        // Status of the application, such as "Pending", "Accepted", or "Rejected"

        public string Status { get; set; }

        // Timestamp for when the application was submitted

        public DateTime AppliedOn { get; set; }
    }
}

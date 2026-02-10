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
    public class Job
    {
        // Represents a job posting in the system, linked to an employer

        [Key]
        public int JobID { get; set; }

        // Foreign key linking to the employer who posted the job

        [ForeignKey("Employer")]
        public int EmployerID { get; set; }

        // Basic details about the job posting

        [Required]
        public string Title { get; set; }

        // A detailed description of the job responsibilities and requirements

        public string Description { get; set; }

        // The location where the job is based, which can be a city or region

        public string CompanyLocation { get; set; }

        // The salary offered for the job, which can be a range or a fixed amount

        public string CTC { get; set; }

        // The date when the job was posted, used for sorting and filtering

        public DateTime PostedDate { get; set; }

        // The date when the job posting expires, after which applications are no longer accepted

        public DateTime ExpiryDate { get; set; }

        // The category or type of job, such as IT, Healthcare, etc., which helps in job classification

        public string Category { get; set; }

        // Indicates whether the job posting is currently active and accepting applications

        public bool IsActive { get; set; }

        // Navigation property linking to the employer who posted the job

        public Employer Employer { get; set; }

        // Navigation property linking to the applications made for this job

        public ICollection<Application> Applications { get; set; }
    }
}


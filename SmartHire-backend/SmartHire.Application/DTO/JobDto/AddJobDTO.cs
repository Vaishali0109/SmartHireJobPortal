using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.JobDto
{
    // DTO for adding a new job posting
    public class AddJobDto
    {
        // ID of the employer posting the job
        public int EmployerId { get; set; }

        // Title or designation of the job (e.g., Software Engineer)
        public string Title { get; set; }

        // Detailed description of the job role and responsibilities
        public string Description { get; set; }

        // Job location (e.g., Hyderabad, Remote, etc.)
        public string CompanyLocation { get; set; }

        // Cost to Company - salary or compensation details (stored as string for flexibility)
        public string CTC { get; set; }

        // Date when the job is posted
        public DateTime PostedDate { get; set; }

        // Deadline after which applications are not accepted
        public DateTime ExpiryDate { get; set; }

        // Category of job (e.g., IT, Finance, Marketing)
        public string Category { get; set; }

        // Flag to indicate if the job is currently active
        public bool IsActive { get; set; }
    }
}

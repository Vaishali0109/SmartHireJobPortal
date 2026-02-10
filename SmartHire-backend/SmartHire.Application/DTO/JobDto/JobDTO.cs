using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.JobDto
{
    // DTO for transferring job data to clients
    public class JobDTO
    {
        // Unique identifier for the job
        public int JobID { get; set; }

        // ID of the employer who posted the job
        public int EmployerID { get; set; }

        // Name of the employer (for display purposes)
        public string EmployerName { get; set; }

        // Name of the company offering the job
        public string CompanyName { get; set; }

        // Contact number of the employer or HR representative
        public string ContactNumber { get; set; }

        // Title or position name of the job
        public string Title { get; set; }

        // Full description of the job role and requirements
        public string Description { get; set; }

        // Physical or remote location of the company
        public string CompanyLocation { get; set; }

        // Compensation details (stored as string for formatting flexibility)
        public string CTC { get; set; }

        // Date on which the job was posted
        public DateTime PostedDate { get; set; }

        // Date after which the job posting expires
        public DateTime ExpiryDate { get; set; }

        // Job category or industry domain (e.g., IT, HR, Marketing)
        public string Category { get; set; }

        //Indicates the numbers of applications received for the job
        public int? ApplicationsCount { get; set; }

        // Indicates if the job is currently open or inactive
        public bool IsActive { get; set; }
    }
}

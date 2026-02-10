using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Domain.Entities
{
    public class Employer
    {
        // Represents an employer in the system, linked to a user account

        [Key,ForeignKey("User")]
        public int EmployerID { get; set; }

        // Company name of the employer, which is required for identification

        public string CompanyName { get; set; }

        // Company Website URL, which can be used for job seekers to learn more about the company

        public string Website { get; set; }

        // Designation of the employer, such as HR Manager or CEO, which helps in understanding the role of the contact person

        public string Designation { get; set; }

        // Contact number for the employer, which is required for communication purposes

        public string ContactNumber { get; set; }

        // Industry in which the employer operates, such as IT, Healthcare, etc., which helps in job classification

        public string Industry { get; set; }

        // Location of the employer, which can be used for job matching and geographical relevance

        public User User { get; set; }

        // Navigation property linking to the user account associated with the employer

        public ICollection<Job> Jobs { get; set; }
    }
}

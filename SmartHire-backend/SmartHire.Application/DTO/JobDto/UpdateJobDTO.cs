using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.JobDto
{
    // DTO for updating limited job fields (used in job update operations)
    public class UpdateJobDTO
    {
        // Updated expiry date of the job posting
        public DateTime? ExpiryDate { get; set; }

        // Indicates if the job is currently active or closed
        public bool? IsActive { get; set; }
    }
}

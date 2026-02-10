
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.AdminDto
{
    public class AllJobSeekersDto
    {
        public int JobSeekerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsApproved { get; set; }
        public bool IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        // JobSeeker-specific fields
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string LinkedInURL { get; set; }
        public string PortfolioURL { get; set; }
        public int Experience { get; set; }
        public string Skills { get; set; }
        public string Education { get; set; }
        public string Address { get; set; }
        public string Bio { get; set; }

        //// Optional counts
        //public int TotalApplications { get; set; }
        //public int TotalResumes { get; set; }

        public int? Application { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.AdminDto
{
    public class AllEmployersDto
    {
        public int EmployerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsAproved { get; set; }
        public bool IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        //employer specific properties
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string Designation { get; set; }
        public string ContactNumber { get; set; }
        public string Industry { get; set; }
        public int JobListing { get; set; }
    }
}
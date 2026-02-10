using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ProfileDto
{
    public class EmployerProfileDto
    {
        public int EmployerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RoleID { get; set; }
        public bool IsAproved { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        //employer specific properties
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string Designation { get; set; }
        public string ContactNumber { get; set; }
        public string Industry { get; set; }

    }
}
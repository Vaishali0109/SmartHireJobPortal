using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ProfileDto
{
    public  class UpdateProfileDto
    {
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
}

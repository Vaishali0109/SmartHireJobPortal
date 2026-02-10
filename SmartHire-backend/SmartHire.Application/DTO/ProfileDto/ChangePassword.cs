using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.ProfileDto
{
    public class ChangePassword
    {
        public int UserID { get; set; }
        public string currentPassword { get; set; }

        public string newPassword { get; set; }
    }
}

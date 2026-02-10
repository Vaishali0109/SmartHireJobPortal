using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.AdminDto
{
    public class ApproveUserDto
    {
        public int UserID { get; set; }
        public bool IsApproved { get; set; }
    }
}

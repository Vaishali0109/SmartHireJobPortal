using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.AdminDto
{
    public  class ActivateUserDto
    {
        public int UserId { get; set; }

        public bool IsActive { get; set; }
    }
}

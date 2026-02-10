using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Domain.Entities
{
    public class Role
    {
        // Represents a role in the system, such as Admin, Job Seeker, or Employer
        [Key]
        public string RoleID { get; set; }

        // The name of the role, which is required for identification

        [Required]
        public string RoleName { get; set; }

        // Collection of users associated with this role
        public ICollection<User> Users { get; set; }
    }
}

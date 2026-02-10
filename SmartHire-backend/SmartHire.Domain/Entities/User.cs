using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Domain.Entities
{
    public class User
    {
        // Primary key for uniquely identifying each user
        [Key]
        public int UserID { get; set; }

        // User's full name is mandatory for identification

        [Required]
        public string FullName { get; set; }

        // Email is required and must follow a valid email format

        [Required, EmailAddress]
        public string Email { get; set; }

        // Stores the hashed password for secure authentication

        [Required]
        public string PasswordHash { get; set; }

        // Foreign key linking the user to a specific role (e.g., Admin, Seeker, Employer)

        [Required]
        [ForeignKey("Role")]
        public string RoleID { get; set; }

        // Indicates whether the user has been approved by the admin

        public bool IsAproved { get; set; }

        // Timestamp for when the user account was created

        public DateTime CreatedAt { get; set; }

        // Flag to check if the user's account is currently active


        public bool IsActive { get; set; }

        // Navigation property to access related role details

        public Role Role { get; set; }

        // Navigation property if the user is a job seeker

        public JobSeeker JobSeeker { get; set; }

        // Navigation property if the user is an employer
        public Employer Employer { get; set; }

        // Collection of resumes associated with the user
        public ICollection<Resume> Resumes { get; set; }
    }
}

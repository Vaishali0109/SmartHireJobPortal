using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SmartHire.Domain.Entities
{
    public  class Resume
    {
        // Primary key for uniquely identifying each resume
        [Key]
        public int ResumeID { get; set; }

        // Foreign key linking the resume to a specific user

        [ForeignKey("User")]
        public int UserID { get; set; }

        // Cover letter associated with the resume

        public string CoverLetter { get; set; }

        // File path where the resume is stored

        public string FilePath { get; set; }

        // Timestamp for when the resume was uploaded

        public DateTime UploadedOn { get; set; }

        // Navigation property to access the user who owns the resume

        public User User { get; set; }

        // Collection of applications associated with this resume

        public ICollection<Application> Applications { get; set; }
    }
}

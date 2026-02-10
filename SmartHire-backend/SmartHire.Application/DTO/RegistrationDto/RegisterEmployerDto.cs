using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SmartHire.Application.DTO.RegistrationDto
{
    public class RegisterEmployerDto
    {
        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is required."), EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required."), MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }
        // Role ID for the user, defaulting to "employer" for Employer registration
        [JsonIgnore]
        public string RoleID { get; set; } = "employer";

        // // Additional fields for Employer registration
        [Required(ErrorMessage = "Company Name is required.")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "Company Website is required.")]
        public string Website { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; }
        [Required(ErrorMessage = "Contact Number is required.")]
        public string ContactNumber { get; set; }
        [Required(ErrorMessage = "Industry is required.")]
        public string Industry { get; set; }
    }
}
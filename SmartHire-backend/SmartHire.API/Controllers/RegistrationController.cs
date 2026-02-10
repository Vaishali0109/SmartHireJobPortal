using Microsoft.AspNetCore.Mvc;
using SmartHire.Application.DTO.RegistrationDto;
using SmartHire.Application.Interfaces;
using System.Threading.Tasks;

namespace SmartHire.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        /// <summary>
        /// Registers an employer by accepting employer-specific details.
        /// </summary>
        [HttpPost("register-employer")]
        public async Task<IActionResult> RegisterEmployer([FromBody] RegisterEmployerDto registerEmployerDto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid employer registration data.");

            await _registrationService.RegisterEmployerAsync(registerEmployerDto);
            return Ok(new { message = "Registration successful" });
        }

        /// <summary>
        /// Registers a job seeker using the provided details.
        /// </summary>
        [HttpPost("register-jobseeker")]
        public async Task<IActionResult> RegisterJobSeeker([FromBody] JobSeekerRegistrationDto dto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid job seeker registration data.");

            await _registrationService.RegisterJobSeekerAsync(dto);
            return Ok(new { message = "Registration successful" });
        }
    }
}

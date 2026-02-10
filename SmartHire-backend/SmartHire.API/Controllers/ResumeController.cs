using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SmartHire.Application.DTO.ResumeDto;
using SmartHire.Application.Interfaces;

namespace SmartHire.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly IResumeService _resumeService;
        private readonly IConfiguration _configuration;

        public ResumeController(IResumeService resumeService, IConfiguration configuration)
        {
            _resumeService = resumeService;
            _configuration = configuration;
        }

        // Existing endpoints...

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddResume([FromBody] ResumeDto resumeDto)
        {
            var result = await _resumeService.AddResumeAsync(resumeDto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteResume(int id)
        {
            var success = await _resumeService.DeleteResumeAsync(id);
            return Ok(new { message = $"Resume with ID {id} deleted successfully." });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetResumeById(int id)
        {
            var resume = await _resumeService.GetResumeByIdAsync(id);
            return Ok(resume);
        }

        [HttpGet("seeker/{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetResumeByUserId(int userId)
        {
            var resume = await _resumeService.GetResumeByUserIdAsync(userId);
            if (resume == null)
            {
                return NotFound(new { message = $"No resume found for user ID {userId}." });
            }
            return Ok(resume);
        }

        // NEW METHOD: Upload Resume file to Azure Blob Storage
        [HttpPost("upload-azure")]
        [AllowAnonymous] // You can adjust authorization as needed
        public async Task<IActionResult> UploadResumeToAzure(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            string connectionString = _configuration["AzureStorage:ConnectionString"];
            string containerName = _configuration["AzureStorage:ContainerName"];

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            string blobName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var blobClient = containerClient.GetBlobClient(blobName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            // Return URL of the uploaded file
            return Ok(new { Url = blobClient.Uri.ToString() });
        }
    }
}

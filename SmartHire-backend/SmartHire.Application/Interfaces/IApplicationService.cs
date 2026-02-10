using SmartHire.Application.DTO.ApplicationDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    public interface IApplicationService
    {
        // Submit a new job application
        Task<int> SubmitApplicationAsync(ApplicationCreateDto dto);

        // View applications submitted by a specific job seeker
        Task<IEnumerable<ApplicationViewDto>> GetApplicationsByJobSeekerAsync(int jobSeekerId);

        // View all applications for a job (for employers)
        Task<IEnumerable<ApplicationViewDto>> GetApplicationsByJobIdAsync(int jobId);

        // Update the status of a job application
        Task<bool> UpdateApplicationStatusAsync(ApplicationUpdateDto dto);

        // Track application status (can be reused for job seeker views)
        Task<ApplicationViewDto> GetApplicationByIdAsync(int applicationId);

        // Filter and sort applications (e.g., by status, date)
        Task<IEnumerable<ApplicationViewDto>> FilterAndSortApplicationsAsync(int jobId, string sortBy, string filterStatus);
    }
}

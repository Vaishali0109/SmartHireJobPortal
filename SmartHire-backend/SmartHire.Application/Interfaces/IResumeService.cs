using SmartHire.Application.DTO.ResumeDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    public interface IResumeService
    {
        Task<ResumeDto> AddResumeAsync(ResumeDto resumeDto);
        Task<ResumeDto> GetResumeByIdAsync(int resumeId);

        Task<ResumeDto> GetResumeByUserIdAsync(int userId);
        Task<bool> DeleteResumeAsync(int resumeId);
        Task<byte[]> DownloadResumeAsync(int resumeId);
    }
}

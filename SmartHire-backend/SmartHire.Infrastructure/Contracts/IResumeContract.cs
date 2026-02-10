using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Contracts
{
    public interface IResumeContract
    {
        Task<Resume> AddResumeAsync(Resume resume);
        Task<bool> DeleteResumeAsync(int resumeId);
        Task<Resume> GetResumeByIdAsync(int resumeId);
        Task<IEnumerable<Resume>> GetResumesByUserIdAsync(int userId);

    }
}

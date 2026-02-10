using SmartHire.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.Contracts
{
    public interface IEmployerContract
    {
        Task<Employer> GetEmployerByIdAsync(int employerId);
        Task<IEnumerable<Employer>> GetAllEmployersAsync();
        Task AddEmployerAsync(Employer employer);
        Task UpdateEmployerAsync(Employer employer);
        Task DeleteEmployerAsync(int employerId);
        Task<IEnumerable<Employer>> SearchEmployersAsync(string searchWord);

        // Uncomment if you want to implement field-based search
        //Task<IEnumerable<Employer>> SearchEmployersAsync(string field, string searchTerm);
    }
}
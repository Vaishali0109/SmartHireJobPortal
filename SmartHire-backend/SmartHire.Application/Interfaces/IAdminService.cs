using SmartHire.Application.DTO.AdminDto;
using SmartHire.Application.DTO.ProfileDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    public interface IAdminService
    {

        Task<IEnumerable<AllEmployersDto>> GetAllEmployersAsync();

        //filter users
        Task<ProfileDto> SearchUserByIdAsync(int userId);
        Task <ProfileDto> SearchUserByEmailAsync(string email);

        //uncomment if you want to implement field-based search
        //Task<IEnumerable<AllEmployersDto>> EmployerFilterAsync(string field, string searchTerm);
        Task<IEnumerable<AllEmployersDto>> EmployerFilterAsync(string searchWord);

        Task<IEnumerable<AllJobSeekersDto>> JobSeekerFilterAsync(string searchWord);

        Task ApproveUserAsync(ApproveUserDto approveDto);

        Task<IEnumerable<AllJobSeekersDto>> GetAllJobSeekersAsync(string? skillFilter = null, int? minExperience = null);

        //Task<IEnumerable<AllJobSeekersDto>> JobSeekerFilterAsync(string searchWord);
        Task ActivateUserAsync(ActivateUserDto activateDto);

        /// <summary>
        /// Application Statistics
        /// </summary>
        Task<Object> AppStatsAsync();

    }
}

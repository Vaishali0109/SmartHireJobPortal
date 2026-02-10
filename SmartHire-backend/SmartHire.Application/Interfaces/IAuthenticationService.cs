using SmartHire.Application.DTO.UserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Interfaces
{
    public interface IAuthenticationService
    {
        
        Task<string> LoginAsync(string email, string password);
        Task<bool> LogoutAsync();
        Task PasswordResetAsync(string email);
    }
}

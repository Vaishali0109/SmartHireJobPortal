using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartHire.Domain.Entities;

namespace SmartHire.Infrastructure.Contracts
{
    public interface IUserContract
    {
        Task<User> GetUserByIdAsync(int userId);
        Task<User> GetUserByEmailAsync(string email);
        Task<Object> GetUserStatsAsync();
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int userId);
        Task<User> ValidateUserCredentialsAsync(string email, string password);
        Task PasswordResetAsync(string email);
    }
}

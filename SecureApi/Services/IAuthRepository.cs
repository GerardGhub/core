using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SecureApi.Models;

namespace SecureApi.Services
{
    public interface IAuthRepository
    {
        Task<User> Register(User user, string password);
        Task<string> Login(string username, string password);
        Task<bool> UserExists(string username);
    }
}
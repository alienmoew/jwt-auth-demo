using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL.Entities;

namespace DAL.IRepositories
{
    public interface IUserRepository
    {
        Task<user?> GetUserByUsernameAsync(string username);
        Task AddAsync(user user);
        Task SaveAsync();
    }
}
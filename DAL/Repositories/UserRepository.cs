using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL.Entities;
using DAL.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AlienDbContext _context;
        public UserRepository(AlienDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(user user)
        {
            await _context.users.AddAsync(user);
        }

        public async Task<user?> GetUserByUsernameAsync(string username)
        {
            return await _context.users.FirstOrDefaultAsync(x => x.username == username);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
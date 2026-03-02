using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.DTOs;
using DAL.IRepositories;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo ;
        private readonly IJwtService _jwt ;
        public UserService(IUserRepository repo, IJwtService jwt)
        {
            _repo  = repo;
            _jwt  = jwt;
        }
        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO dto)
        {
            var user = await _repo.GetUserByUsernameAsync(dto.Username);
            if (user == null) return null!;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.password_hash)) return null!;

            var token = _jwt.GenerateToken(user);

            return new LoginResponseDTO
            {
                AccessToken = token
            };
        }
    }
}
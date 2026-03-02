using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL.Entities;

namespace BLL.Services
{
    public interface IJwtService
    {
        string GenerateToken(user user);
    }
}
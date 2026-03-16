using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Security
{
    public class JwtTokenService : IJwtTokenService
    {
        public string GenerateToken(User user, IList<string> roles)
        {
            throw new NotImplementedException();
        }
    }
}

using D1Tech.Core.Configurations;
using D1Tech.Core.DTOs;
using D1Tech.Core.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace D1Tech.Core.Services
{
    public interface ITokenService
    {
        Task<TokenDto> CreateToken(UserApp userApp);
        ClientTokenDto CreateTokenByClient(Client client);
        bool ValidateToken(string token, out ClaimsPrincipal principal);
    }
}

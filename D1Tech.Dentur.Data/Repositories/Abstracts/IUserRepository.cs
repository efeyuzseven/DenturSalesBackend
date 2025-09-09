using D1Tech.Core.Entities.Concretes;
using D1Tech.Core.Repositories;
using D1Tech.Dentur.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1Tech.Dentur.Data.Repositories.Abstracts
{
    public interface IUserRepository : IGenericRepository<UserApp, string>
    {
        Task<List<UserAppRole>> GetAllRolesAsync();
    }
}

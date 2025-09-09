using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.DTOs.User;

namespace D1Tech.Core.Services
{
    public interface IUserRoleService
    {
        public Task<Response<NoDataDto>> CreateUserRole(CreateRoleDto createRoleDto);

        public Task<Response<ICollection<UserRoleDto>>> GetUserRoles();
    }
}

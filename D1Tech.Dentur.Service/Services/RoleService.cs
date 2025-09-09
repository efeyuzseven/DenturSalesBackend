using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.DTOs.User;
using D1Tech.Core.Services;
using D1Tech.Dentur.Entities.Concretes;
using Microsoft.AspNetCore.Identity;

namespace D1Tech.Dentur.Service.Services
{
    public class RoleService : IUserRoleService
    {
        private readonly RoleManager<UserAppRole> _roleManager;

        public RoleService(RoleManager<UserAppRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<Response<NoDataDto>> CreateUserRole(CreateRoleDto createRoleDto)
        {
            if (!await _roleManager.RoleExistsAsync(createRoleDto.RoleName))
            {
                await _roleManager.CreateAsync(new() { Name = createRoleDto.RoleName });
            }
            else
            {

            }

            return Response<NoDataDto>.Success(201);
        }

        public Task<Response<ICollection<UserRoleDto>>> GetUserRoles()
        {
            ICollection<UserAppRole> userRoles = _roleManager.Roles.ToList();

            ICollection<UserRoleDto> userRoleDtos = ObjectMapper.Mapper.Map<ICollection<UserRoleDto>>(userRoles);

            return Task.FromResult(Response<ICollection<UserRoleDto>>.Success(userRoleDtos, 200));
        }
    }
}

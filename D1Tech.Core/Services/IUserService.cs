using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.DTOs.User;

namespace D1Tech.Core.Services
{
    public interface IUserService
    {
        Task<Response<UserAppDto>> CreateUserAsync(CreateUserDto userDto);

        Task<Response<NoDataDto>> AddRoleToUserAsync(AddRoleToUserDto addRoleToUserDto);

        Task<Response<UserAppDto>> GetUserByNameAsync(string username);

        Task<Response<NoDataDto>> ChangePassword(ChangePasswordDto changePasswordDto);

        Task<Response<IEnumerable<string>>> GetRolesByUserId(string userId);

        Task<Response<NoDataDto>> ForgotPassword(ForgotPasswordDto forgotPasswordDto);

        Task<Response<NoDataDto>> ResetPassword(ResetPasswordDto resetPasswordDto);

        Task<Response<IEnumerable<string>>> GetUserAbilitiesAsync(string userId);
        Task<Response<IEnumerable<UserRoleDto>>> GetAllRolesAsync();
    }
}

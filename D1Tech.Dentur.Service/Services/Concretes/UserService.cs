using D1Tech.Dentur.Service.Utilities;
using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Dentur.Shared.Exceptions;
using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.DTOs.User;
using D1Tech.Core.Entities.Concretes;
using D1Tech.Core.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using D1Tech.Dentur.Service.Services.Abstracts;
using D1Tech.Dentur.Data.Repositories.Abstracts;

namespace D1Tech.Dentur.Service.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly UserManager<UserApp> _userManager;
        private readonly ILogger<UserService> _logger;
        private readonly ISharedIdentityService _sharedIdentityService;
        private readonly IAbilityService _abilityService;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public UserService(
            UserManager<UserApp> userManager,
            ILogger<UserService> logger,
            ISharedIdentityService sharedIdentityService,
            IConfiguration configuration,
            IAbilityService abilityService,
            IUserRepository userRepository
            )
        {
            _userManager = userManager;
            _logger = logger;
            _sharedIdentityService = sharedIdentityService;
            _abilityService = abilityService;
            _configuration = configuration;
            _userRepository = userRepository;
        }

        public async Task<Response<NoDataDto>> AddRoleToUserAsync(AddRoleToUserDto addRoleToUserDto)
        {
            var user = await _userManager.FindByEmailAsync(addRoleToUserDto.UserName);

            if (user == null)
            {
                return Response<NoDataDto>.Fail(errorMessage: "User not found", statusCode: 404, isShow: true);
            }

            await _userManager.AddToRoleAsync(user, addRoleToUserDto.RoleName);

            return Response<NoDataDto>.Success(201);
        }

        public async Task<Response<UserAppDto>> CreateUserAsync(CreateUserDto userDto)
        {

            var user = new UserApp { Email = userDto.Email, UserName = userDto.UserName };

            var result = await _userManager.CreateAsync(user, userDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(x => x.Description).ToList();

                return Response<UserAppDto>.Fail(new ErrorDto(errors, true), 400);
            }

            return Response<UserAppDto>.Success(ObjectMapper.Mapper.Map<UserAppDto>(user), 200);
        }

        public async Task<Response<UserAppDto>> GetUserByNameAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);

            if (user == null) Response<UserAppDto>.Fail("UserName not found", 400, true);

            return Response<UserAppDto>.Success(ObjectMapper.Mapper.Map<UserAppDto>(user), 200);
        }

        public async Task<Response<NoDataDto>> ChangePassword(ChangePasswordDto changePassword)
        {
            var loggedUserId = _sharedIdentityService.GetUserId;
            var loggedUser = await _userManager.FindByIdAsync(loggedUserId);

            if (loggedUser == null) return Response<NoDataDto>.Fail("Parola değişikliği yapabilmek için lütfen giriş yapınız", 403, true);

            if (!await _userManager.CheckPasswordAsync(loggedUser, changePassword.OldPassword)) return Response<NoDataDto>.Fail("Girilen eski parola hatalıdır", 403, true);



            var token = await _userManager.GeneratePasswordResetTokenAsync(loggedUser);
            var result = await _userManager.ResetPasswordAsync(loggedUser, token, changePassword.NewPassword);

            if (!result.Succeeded)
            {
                var errors = new ErrorDto();

                foreach (var item in result.Errors)
                {
                    errors.Errors.Add(item.Description);

                }
                return Response<NoDataDto>.Fail(errors, 400);

            }

            return Response<NoDataDto>.Success(204);
        }

        public async Task<Response<IEnumerable<string>>> GetRolesByUserId(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                throw new NotFoundException("Kullanıcı kaydına ulaşılamamıştır.");
            }
            var roles = await _userManager.GetRolesAsync(user);

            return Response<IEnumerable<string>>.Success(roles, 200);
        }

        public async Task<Response<NoDataDto>> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            UserApp user = _userManager.Users.FirstOrDefault(x => x.Email == forgotPasswordDto.Email) ?? throw new NotFoundException();

            string passwordResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            string url = $"{_configuration["ResetPasswordUrl"]}";
            url += $"?token={passwordResetToken}";
            url += $"&email={forgotPasswordDto.Email}";

            MaillingHelper.Instance().SendMail(forgotPasswordDto.Email, "Şifrenizi Sıfırlayın", $@"
Merhaba,

Şifre sıfırlama talebinde bulunduğunuz için size bu e-postayı gönderiyoruz. Yeni bir şifre oluşturmak için aşağıdaki bağlantıya tıklayın.

{url}

Şifre değişikliği talebinde bulunmadıysanız lütfen bu e-postayı dikkate almayın.");

            return Response<NoDataDto>.Success(204);
        }

        public async Task<Response<NoDataDto>> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            UserApp user = _userManager.Users.FirstOrDefault(x => x.Email == resetPasswordDto.Email) ?? throw new NotFoundException();

            var resetPasswordResult = await _userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword);
            if (resetPasswordResult.Succeeded == false)
            {
                string errors = string.Join("\n", resetPasswordResult.Errors.Select(x => x.Description));
                throw new CustomException(errors);
            }

            return Response<NoDataDto>.Success(204);
        }
        public async Task<Response<IEnumerable<string>>> GetUserAbilitiesAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found with ID: {UserId}", userId);
                    return Response<IEnumerable<string>>.Fail("User not found", 404, true);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var isAdminOrSuperAdmin = roles.Any(r => r == "Admin" || r == "SuperAdmin");

                if (isAdminOrSuperAdmin)
                {
                    var allAbilities = await _abilityService.GetAllAsync();
                    if (!allAbilities.IsSuccess)
                    {
                        return Response<IEnumerable<string>>.Fail(
                            allAbilities.Error.ToString(),
                            allAbilities.StatusCode,
                            true
                        );
                    }

                    return Response<IEnumerable<string>>.Success(
                        allAbilities.Data.Select(a => a.Name),
                    200
                    );
                }

                // For non-admin users, return empty abilities or implement role-based abilities
                return Response<IEnumerable<string>>.Success(new List<string>(), 200);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user abilities for userId: {UserId}", userId);
                return Response<IEnumerable<string>>.Fail(
                    "An error occurred while retrieving user abilities",
                    500,
                    true
                );
            }
        }

        public async Task<Response<IEnumerable<Core.DTOs.User.UserRoleDto>>> GetAllRolesAsync()
        {
            try
            {
                var roles = await _userRepository.GetAllRolesAsync();
                var roleDtos = roles.Select(role => new Core.DTOs.User.UserRoleDto
                {
                    Id = role.Id,
                    Name = role.Name
                });

                return Response<IEnumerable<Core.DTOs.User.UserRoleDto>>.Success(roleDtos, 200);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all roles");
                return Response<IEnumerable<Core.DTOs.User.UserRoleDto>>.Fail("Failed to retrieve roles", 500, true);
            }
        }
    }

    

}

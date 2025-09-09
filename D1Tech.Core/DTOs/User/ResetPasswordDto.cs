using D1Tech.Core.Entities.Abstracts;

namespace D1Tech.Core.DTOs.User
{
    public class ResetPasswordDto : IDTO
    {
        public string Email { get; set; }

        public string Token { get; set; }

        public string NewPassword { get; set; }
    }
}

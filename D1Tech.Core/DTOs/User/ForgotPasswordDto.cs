using D1Tech.Core.Entities.Abstracts;

namespace D1Tech.Core.DTOs.User
{
    public class ForgotPasswordDto : IDTO
    {
        public string Email { get; set; }
    }
}

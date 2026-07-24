using System.Threading.Tasks;
using dotnetapp.Models;

namespace dotnetapp.Services
{
    public interface IAuthService
    {
        Task<(int, string)> Registration(User model, string role);

        Task<(int, string)> Login(LoginModel model);

        Task<(bool, string)> SendVerificationOtpAsync(string email);

        Task<(bool, string)> VerifyEmailAsync(string email, string code);

        Task<(bool, string)> ForgotPasswordAsync(string email);

        Task<(bool, string)> ResetPasswordAsync(
            string email,
            string code,
            string newPassword);
    }
}
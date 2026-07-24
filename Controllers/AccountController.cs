using System.Threading.Tasks;
using dotnetapp.Models.DTOs;
using dotnetapp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/account")]
    [AllowAnonymous]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(
            [FromBody] EmailRequest request)
        {
            var result = await _authService
                .SendVerificationOtpAsync(request.Email);

            return Respond(result);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyOtpRequest request)
        {
            var result = await _authService
                .VerifyEmailAsync(request.Email, request.Code);

            return Respond(result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] EmailRequest request)
        {
            var result = await _authService
                .ForgotPasswordAsync(request.Email);

            return Respond(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordRequest request)
        {
            var result = await _authService.ResetPasswordAsync(
                request.Email,
                request.Code,
                request.NewPassword);

            return Respond(result);
        }

        private IActionResult Respond((bool Success, string Message) result)
        {
            if (result.Success)
            {
                return Ok(new { message = result.Message });
            }

            return BadRequest(new { message = result.Message });
        }
    }
}
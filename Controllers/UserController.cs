using System.Security.Claims;
using dotnetapp.Models;
using dotnetapp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("profile")]
        public async Task<ActionResult<User>> GetProfile()
        {
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value);

            var user = await _userService.GetProfile(userId);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPut("profile")]
        public async Task<ActionResult> UpdateProfile(
            [FromBody] User user)
        {
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value);

            var result =
                await _userService.UpdateProfile(
                    userId,
                    user);

            if (!result)
                return NotFound("User not found");

            return Ok("Profile updated successfully");
        }

        [HttpDelete("profile")]
        public async Task<ActionResult> DeleteProfile()
        {
            var userId = int.Parse(
                User.FindFirst("UserId")!.Value);

            var result =
                await _userService.DeleteProfile(userId);

            if (!result)
                return NotFound("User not found");

            return Ok("Account deleted successfully");
        }
    }
}
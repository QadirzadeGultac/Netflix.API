
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.Users;
using Netflix.API.Services.Users;

namespace Netflix.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(
            RefreshTokenRequestDto dto)
        {
            try
            {
                var result = await _userService.RefreshTokenAsync(dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}

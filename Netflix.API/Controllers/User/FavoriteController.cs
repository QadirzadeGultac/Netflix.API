using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.Favorites;
using Netflix.API.Services.Favorites;
using System.Security.Claims;

namespace Netflix.API.Controllers.User
{
    [ApiController]
    [Route("api/favorites")]
    [Authorize(Roles = "User" )]
    [ApiExplorerSettings(GroupName = "User")]
    public class FavoriteController : ControllerBase
    {
        private readonly FavoriteService _favoriteService;
        public FavoriteController(FavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateFavoriteDto dto)
        {
            var result = await _favoriteService.CreateAsync(dto, GetCurrentUserId());
            return Ok(result);
        }

        [HttpGet("profile/{profileId}")]
        public async Task<IActionResult> GetByProfileId(string profileId)
        {
            var result = await _favoriteService.GetByProfileIdAsync(profileId, GetCurrentUserId());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _favoriteService.DeleteAsync(id, GetCurrentUserId());

            if (!result)
            {
                return NotFound("Favorite tapılmadı.");
            }
            return Ok(result);
        }
    }
}

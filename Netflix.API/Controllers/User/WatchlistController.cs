using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.Watchlist;
using Netflix.API.Services.Watchlist;
using System.Security.Claims;

namespace Netflix.API.Controllers.User
{
    [Authorize(Roles = "User")]
    [ApiController]
    [Route("api/watchlist")]
    [ApiExplorerSettings(GroupName = "User")]
    public class WatchlistController : ControllerBase
    {
        private readonly WatchlistService _watchlistService;
        public WatchlistController(WatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddToWatchlistDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _watchlistService.AddAsync(dto, userId);
            if (!result)
            {
                return BadRequest("Profil və ya kontent tapılmadı, yaxud kontent artıq Watchlist-də mövcuddur.");
            }
            return Ok("Kontent Watchlist-ə uğurla əlavə edildi.");
        }
        [HttpGet("{profileId}")]
        public async Task<IActionResult> GetByProfileId(string profileId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var result = await _watchlistService.GetByProfileIdAsync(profileId, userId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _watchlistService.DeleteAsync(id, userId);
            if (!result)
            {
                return NotFound("Watchlist qeydi tapılmadı.");
            }
            return NoContent();
        }
    }
}

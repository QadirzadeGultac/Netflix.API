using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.WatchHistory;
using Netflix.API.Services.WatchHistory;
using System.Security.Claims;

namespace Netflix.API.Controllers.User
{
    [ApiController]
    [Authorize(Roles = "User")]
    [Route("api/watch-history")]
    [ApiExplorerSettings(GroupName = "User")]
    public class WatchHistoryController : ControllerBase
    {
        private readonly WatchHistoryService _watchHistoryService;
        public WatchHistoryController(WatchHistoryService watchHistoryService)
        {
            _watchHistoryService = watchHistoryService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateWatchHistoryDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _watchHistoryService.CreateAsync(dto, userId);
            if (!result)
            {
                return BadRequest("Invalid profile, content or episode.");
            }
            return Ok("Watch history created successfully.");
        }

        [HttpGet("profile/{profileId}")]
        public async Task<IActionResult> GetByProfileId(string profileId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _watchHistoryService.GetByProfileIdAsync(profileId, userId);

            if(result == null)
            {
                return NotFound("Profile not found.");
            }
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

            var result = await _watchHistoryService.DeleteAsync(id, userId);

            if (!result)
            {
                return NotFound("Watch history not found.");
            }
            return NoContent();
        }
    }
}

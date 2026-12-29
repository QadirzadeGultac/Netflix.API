using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.Services.Episodes;
using Netflix.API.DTOs.Episodes;
namespace Netflix.API.Controllers.Admin
{
    
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/episodes")]
    [ApiExplorerSettings(GroupName = "Admin")]
    public class EpisodeController : ControllerBase
    {
        private readonly EpisodeService _episodeService;
        public EpisodeController(EpisodeService episodeService)
        {
            _episodeService = episodeService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEpisodeDto dto)
        {
            var result = await _episodeService.CreateAsync(dto);
            if(result == null)
            {
                return NotFound("Content not found.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _episodeService.GetByIdAsync(id);
            if(result == null)
            {
                return NotFound("Episode not found.");
            }
            return Ok(result);
        }
        [HttpGet("content/{contentId}")]
        public async Task<IActionResult> GetByContentId(string contentId)
        {
            var result = await _episodeService.GetByContentIdAsync(contentId);
           
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateEpisodeDto dto)
        {
            var result = await _episodeService.UpdateAsync(id, dto);
            if (result == null)
            {
                return NotFound("Episode not found.");
            }
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _episodeService.DeleteAsync(id);
            if (!result)
            {
                return NotFound("Episode not found.");
            }
            return NoContent();
        }
    }
}

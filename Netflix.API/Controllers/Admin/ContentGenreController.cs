using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.ContentGenres;
using Netflix.API.Services.ContentGenres;

namespace Netflix.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/content-genres")]
    [ApiExplorerSettings(GroupName = "Admin")]
    public class ContentGenreController : ControllerBase
    {
        private readonly ContentGenreService _contentGenreService;

        public ContentGenreController(ContentGenreService contentGenreService)
        {
            _contentGenreService = contentGenreService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddContentGenreDto dto)
        {
            var contentGenre = await _contentGenreService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = contentGenre.Id },
                contentGenre);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contentGenres = await _contentGenreService.GetAllAsync();
            return Ok(contentGenres);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var contentGenre = await _contentGenreService.GetByIdAsync(id);
            if(contentGenre == null)
            {
                return NotFound("Kontent-janr əlaqəsi tapılmadı.");
            }
            return Ok(contentGenre);
        }

        [HttpGet("content/{contentId}")]
        public async Task<IActionResult> GetByContentId(string contentId)
        {
            var contentGenres = await _contentGenreService.GetByContentIdAsync(contentId);
             return Ok(contentGenres);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _contentGenreService.DeleteAsync(id);
            if (!result)
            {
                return NotFound("Kontent-janr əlaqəsi tapılmadı.");
            }

            return NoContent();
        }
    }
}

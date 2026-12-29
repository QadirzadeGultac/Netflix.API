using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.Genres;
using Netflix.API.Services.Genres;

namespace Netflix.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/genres")]
    [ApiExplorerSettings(GroupName = "Admin")]
    public class GenreController : ControllerBase
    {
        private readonly GenreService _genreService;
        public GenreController(GenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGenreDto dto)
        {
            var genre = await _genreService.CreateAsync(dto);
            return CreatedAtAction(
               nameof(GetById),
               new { id = genre.Id },
               genre);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            if(genre == null)
            {
                return NotFound("Janr tapılmadı.");
            }
            return Ok(genre);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var genre = await _genreService.GetAllAsync();
            return Ok(genre);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateGenreDto dto)
        {
            var result = await _genreService.UpdateAsync(id, dto);
            if (!result)
            {
                return NotFound("Janr tapılmadı.");
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _genreService.DeleteAsync(id);
            if (!result)
            {
                return NotFound("Janr tapılmadı.");
            }
            return NoContent();
        }

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Netflix.API.DTOs.Contents;
using Netflix.API.Services.Contents;

namespace Netflix.API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/contents")]
    [ApiExplorerSettings(GroupName = "Admin")]
    public class ContentsController : ControllerBase
    {
        private readonly ContentService _contentService;

        public ContentsController(ContentService contentService)
        {
            _contentService = contentService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateContentDto dto)
        {
            var result = await _contentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
                );
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _contentService.GetAllAsync();
            return Ok( result );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var result = await _contentService.GetByIdAsync(id);
                return Ok( result );
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateContentDto dto)
        {
            try
            {
                var result = await _contentService.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (string id)
        {
            try
            {
                await _contentService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new {message = ex.Message });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Kontent digər məlumatlarla əlaqəli olduğu üçün silinə bilməz."
                });
            }
        }
    }
}

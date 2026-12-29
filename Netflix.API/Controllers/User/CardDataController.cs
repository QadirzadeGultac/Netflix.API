using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Netflix.API.DTOs.CardData;
using Netflix.API.Services.CardData;

namespace Netflix.API.Controllers.User
{
    [Route("api/user/card-data")]
    [ApiController]
    [Authorize(Roles = "User")]
    [ApiExplorerSettings(GroupName = "User")]
    public class CardDataController : ControllerBase
    {
        private readonly CardDataService _cardDataService;

        public CardDataController(CardDataService cardDataService)
        {
            _cardDataService = cardDataService;
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCardDataDto dto)
        {
            var userId = GetUserId();

            if (userId == null)
                return Unauthorized();

            await _cardDataService.CreateAsync(dto, userId);
            return Ok(new { message = "Card added successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetMyCards()
        {
            var userId = GetUserId();

            if (userId == null)
                return Unauthorized();

            var cards = await _cardDataService.GetByUserIdAsync(userId);

            return Ok(cards);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var userId = GetUserId();

            if (userId == null)
                return Unauthorized();

            var card = await _cardDataService.GetByIdAsync(id, userId);

            if (card == null)
                return NotFound();

            return Ok(card);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var userId = GetUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _cardDataService.DeleteAsync(id, userId);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
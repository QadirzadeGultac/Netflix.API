using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.API.DTOs.UserSubscriptions;
using Netflix.API.Services.UserSubscriptions;
using System.Security.Claims;

namespace Netflix.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/user-subscriptions")]
    public class UserSubscriptionsController : ControllerBase
    {
        private readonly UserSubscriptionService _userSubscriptionService;

        public UserSubscriptionsController(UserSubscriptionService userSubscriptionService)
        {
            _userSubscriptionService = userSubscriptionService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserSubscriptionDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var result = await _userSubscriptionService.CreateAsync(userId, dto);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("my-subscriptions")]
        public async Task<IActionResult> GetMySubscriptions()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                var result = await _userSubscriptionService.GetByUserIdAsync(userId);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveSubscription()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var result = await _userSubscriptionService.GetActiveByUserIdAsync(userId);
                return Ok(result);
            }

            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/auto-renew")]
        public async Task<IActionResult> UpdateAutoRenew(string id, UpdateUserSubscriptionDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                var result = await _userSubscriptionService.UpdateAutoRenewAsync(userId, id, dto);
                return Ok(result);
            }

            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch(UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("cancel")]
        public async Task<IActionResult> Cancel()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                await _userSubscriptionService.CancelAsync(userId);

                return NoContent();
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}

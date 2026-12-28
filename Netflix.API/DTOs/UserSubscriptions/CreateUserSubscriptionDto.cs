using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.UserSubscriptions
{
    public class CreateUserSubscriptionDto
    {
        [Required]
        public string PlanId { get; set; } = string.Empty;

        [Required]
        public string CardDataId { get; set; } = string.Empty;

        public bool AutoRenew { get; set; } = true;
    }
}

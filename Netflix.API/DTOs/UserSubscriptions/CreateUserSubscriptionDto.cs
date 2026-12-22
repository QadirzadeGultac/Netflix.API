using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.UserSubscriptions
{
    public class CreateUserSubscriptionDto
    {
        [Range(1, long.MaxValue)]
        public long PlanId { get; set; }

        [Range(1, long.MaxValue)]
        public long CardDataId { get; set; }

        public bool AutoRenew { get; set; } = true;
    }
}

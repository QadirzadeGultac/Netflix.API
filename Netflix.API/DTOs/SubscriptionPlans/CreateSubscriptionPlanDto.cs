using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.SubscriptionPlans
{
    public class CreateSubscriptionPlanDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01 , 999999)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(30)]
        public string BillingCycle { get; set; } = string.Empty;

        [Range(1, 10)]
        public int MaxProfiles { get; set; }

        [Range(1, 10)]
        public int MaxStreams { get; set; }

        [Required]
        [StringLength(30)]
        public string MaxQuality { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

    }
}

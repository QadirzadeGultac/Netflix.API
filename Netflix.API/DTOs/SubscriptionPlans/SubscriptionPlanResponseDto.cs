namespace Netflix.API.DTOs.SubscriptionPlans
{
    public class SubscriptionPlanResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string BillingCycle { get; set; } = string.Empty;
        public int MaxProfiles { get; set; }
        public int MaxStreams { get; set; }
        public string MaxQuality { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}

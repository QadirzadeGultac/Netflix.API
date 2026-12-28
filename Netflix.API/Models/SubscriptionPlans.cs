namespace Netflix.API.Models
{
    public class SubscriptionPlans
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string BillingCycle { get; set; } = string.Empty;
        public int MaxProfiles { get; set; }
        public int MaxStreams { get; set; }
        public string MaxQuality { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public ICollection<UserSubscriptions> UserSubscriptions { get; set; } = new List<UserSubscriptions>();

    }
}

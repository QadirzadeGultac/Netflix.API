namespace Netflix.API.Models
{
    public class UserSubscriptions
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = string.Empty;
        public string PlanId { get; set; } = string.Empty;
        public string CardDataId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public DateTime? CanceledAt { get; set; }

        public Users User { get; set; } = null!;
        public SubscriptionPlans Plan { get; set; } = null!;
        public CardData CardData { get; set; } = null!;
        public ICollection<Payments> Payments { get; set; } = new List<Payments>();
    }
}

namespace Netflix.API.Models
{
    public class UserSubscriptions
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long PlanId { get; set; }
        public long CardDataId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public DateTime? CanceledAt { get; set; }

        public Users User { get; set; } = null!;
        public SubscriptionPlans Plan { get; set; } = null!;
        public CardData CardData { get; set; } = null!;
        public ICollection<Payments> Payments { get; set; } = new List<Payments>();
    }
}

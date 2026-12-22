namespace Netflix.API.Models
{
    public class Payments
    {
        public long Id { get; set; }
        public long UserSubscriptionId { get; set; }
        public long CardDataId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProviderTransactionId { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }

        public UserSubscriptions UserSubscription { get; set; } = null!;
        public CardData CardData { get; set; } = null!;
    }
}

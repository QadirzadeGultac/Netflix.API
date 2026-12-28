namespace Netflix.API.Models
{
    public class Payments
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserSubscriptionId { get; set; } = string.Empty;
        public string CardDataId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProviderTransactionId { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }

        public UserSubscriptions UserSubscription { get; set; } = null!;
        public CardData CardData { get; set; } = null!;
    }
}

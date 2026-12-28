namespace Netflix.API.DTOs.Payments
{
    public class PaymentResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserSubscriptionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProviderTransactionId { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
    }
}

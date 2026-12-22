namespace Netflix.API.DTOs.UserSubscriptions
{
    public class UserSubscriptionResponseDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public DateTime? CanceleAt { get; set; }
    }
}

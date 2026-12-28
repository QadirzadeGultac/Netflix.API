namespace Netflix.API.Models
{
    public class CardData
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = string.Empty;
        public string CardToken { get; set; } = string.Empty;
        public string LastFourDigits { get; set; } = string.Empty;
        public string CardBrand { get; set; } = string.Empty;
        public int ExpMonth { get; set; }
        public int ExpYear { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }

        public Users User { get; set; } = null!;
        public ICollection<UserSubscriptions> UserSubscriptions { get; set; } = new List<UserSubscriptions>();
        public ICollection<Payments> Payments { get; set; } = new List<Payments>();
    }
}

namespace Netflix.API.Models
{
    public class RefreshTokens
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RevokedAt { get; set; }

        public Users User { get; set; } = null!;
    }
}

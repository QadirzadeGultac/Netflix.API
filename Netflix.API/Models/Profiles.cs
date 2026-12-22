namespace Netflix.API.Models
{
    public class Profiles
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsKids { get; set; }
        public string AvatarUrl { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Users User { get; set; } = null!;

        public ICollection<Watchlist> Watchlist { get; set; } = new List<Watchlist>();
        public ICollection<WatchHistory> WatchHistory { get; set; } = new List<WatchHistory>();

    }
}

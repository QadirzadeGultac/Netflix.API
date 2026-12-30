namespace Netflix.API.Models
{
    public class Profiles
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsKids { get; set; }
        public string AvatarUrl { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Users User { get; set; } = null!;

        public ICollection<Watchlist> Watchlist { get; set; } = new List<Watchlist>();
        public ICollection<WatchHistory> WatchHistory { get; set; } = new List<WatchHistory>();
        public ICollection<Favorite> Favorite { get; set; } = new List<Favorite>();
    }
}

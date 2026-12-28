namespace Netflix.API.Models
{
    public class WatchHistory
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProfileId { get; set; } = string.Empty;
        public string ContentId { get; set; } = string.Empty;
        public string? EpisodeId { get; set; }
        public int WatchedDurationSeconds { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime LastWatchedAt { get; set; } = DateTime.UtcNow;

        public Profiles Profile { get; set; } = null!;
        public Contents Content { get; set; } = null!;
        public Episode? Episode { get; set; }

    }
}

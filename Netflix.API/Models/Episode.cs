namespace Netflix.API.Models
{
    public class Episode
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ContentId { get; set; } = string.Empty;
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }

        public Contents Content { get; set; } = null!;
        public ICollection<WatchHistory> WatchHistories { get; set; }
            = new List<WatchHistory>();
    }
}

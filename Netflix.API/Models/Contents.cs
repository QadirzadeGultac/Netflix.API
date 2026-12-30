namespace Netflix.API.Models
{
    public class Contents
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Descriptions { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string AgeRating { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string? TrailerUrl { get; set; }
        public string? VideoUrl { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Watchlist> Watchlist { get; set; } = new List<Watchlist>();
        public ICollection<WatchHistory> WatchHistory { get; set; } = new List<WatchHistory>();
        public ICollection<Episode> Episode { get; set; } = new List<Episode>();
        public ICollection<ContentGenres> ContentGenres { get; set; } = new List<ContentGenres>();
        public ICollection<Favorite> Favorite { get; set; } = new List<Favorite>();
    }
}

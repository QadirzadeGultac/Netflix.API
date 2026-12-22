namespace Netflix.API.Models
{
    public class WatchHistory
    {
        public long Id { get; set; }
        public long ProfileId { get; set; }
        public long ContentId { get; set; }
        public long? EpisodeId { get; set; }
        public int WatchedDurationSeconds { get; set; }
        public  bool IsCompleted { get; set; }
        public DateTime LastWatchedAt { get; set; }

        public Profiles Profiles { get; set; } = null!;
        public Contents Contents { get; set; } = null!;
        public Episode? Episode { get; set; }


    }
}

namespace Netflix.API.DTOs.WatchHistory
{
    public class WatchHistoryResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string ProfileId { get; set; } = string.Empty;
        public string ContentId {  get; set; } = string.Empty;
        public string ContentName {  get; set; } = string.Empty;
        public string? EpisodeId { get; set; }
        public string? EpisodeName {  get; set; }
        public int WatchedDurationSeconds { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime LastWatchedAt { get; set; }
    }
}

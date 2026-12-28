using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.WatchHistory
{
    public class CreateWatchHistoryDto
    {
        [Required]
        public string ProfileId {get; set;} = string.Empty;
        [Required]
        public string ContentId {get; set;} = string.Empty;
        [Required]
        public string? EpisodeId { get; set;}
        [Range(0, int.MaxValue)]
        public int WatchedDurationSeconds { get; set;}
        public bool IsCompleted { get; set;}

    }
}

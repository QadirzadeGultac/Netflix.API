using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Episodes
{
    public class CreateEpisodeDto
    {
        [Required]
        public string ContentId { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SeasonNumber { get; set; }

        [Range(1, int.MaxValue)]
        public int EpisodeNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int DurationMinutes { get; set; }

        [Required]
        public string VideoUrl { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }
    }
}
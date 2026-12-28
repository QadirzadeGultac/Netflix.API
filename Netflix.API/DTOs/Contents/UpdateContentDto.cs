using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Contents
{
    public class UpdateContentDto
    {

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Descriptions { get; set; } = string.Empty;

        [Required]
        public string ContentType { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int ReleaseYear { get; set; }

        [Range(1, 1000)]
        public int? DurationMinutes { get; set; }

        [Required]
        public string AgeRating { get; set; } = string.Empty;

        [Required]
        public string Language { get; set; } = string.Empty;

        [Required]
        public string ThumbnailUrl { get; set; } = string.Empty;

        public string? TrailerUrl { get; set; }

        public string? VideoUrl { get; set; }
    }
}

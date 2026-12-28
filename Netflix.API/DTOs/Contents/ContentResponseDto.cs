namespace Netflix.API.DTOs.Contents
{
    public class ContentResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Descriptions { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string AgeRating { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string? TrailerUrl { get; set; }
        public decimal Rating { get; set; }
    }
}
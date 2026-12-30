namespace Netflix.API.DTOs.Favorites
{
    public class FavoriteResponseDto
    {
        public string Id { get; set; } = string.Empty;

        public string ProfileId { get; set; } = string.Empty;

        public string ContentId { get; set; } = string.Empty;

        public string ContentName { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
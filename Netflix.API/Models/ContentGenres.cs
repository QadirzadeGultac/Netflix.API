namespace Netflix.API.Models
{
    public class ContentGenres
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ContentId { get; set; } = string.Empty;
        public string GenreId { get; set; } = string.Empty;

        public Contents Content { get; set; } = null!;
        public Genres Genre { get; set; } = null!;

    }
}

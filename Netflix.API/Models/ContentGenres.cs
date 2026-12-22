namespace Netflix.API.Models
{
    public class ContentGenres
    {
        public long Id { get; set; }
        public long ContentId { get; set; }
        public long GenreId { get; set; }

        public Contents Content { get; set; } = null!;
        public Genres Genre { get; set; } = null!;

    }
}

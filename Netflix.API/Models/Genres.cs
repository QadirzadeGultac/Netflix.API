namespace Netflix.API.Models
{
    public class Genres
    {
        public long Id { get; set; }
        public string Genre { get; set; } = string.Empty;

        public ICollection<ContentGenres> ContentGenres { get; set; } = new List<ContentGenres>();
    }
}

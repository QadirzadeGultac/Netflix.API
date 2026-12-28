namespace Netflix.API.Models
{
    public class Genres
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Genre { get; set; } = string.Empty;

        public ICollection<ContentGenres> ContentGenres { get; set; } = new List<ContentGenres>();
    }
}

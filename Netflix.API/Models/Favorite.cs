namespace Netflix.API.Models
{
    public class Favorite
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProfileId { get; set; } = string.Empty;
        public string ContentId {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Profiles Profile { get; set; } = null!;
        public Contents Content { get; set; } = null!;
    }
}

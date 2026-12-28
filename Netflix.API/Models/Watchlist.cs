using System.Reflection.Metadata;

namespace Netflix.API.Models
{
    public class Watchlist
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProfileId { get; set; } = string.Empty;
        public string ContentId { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public Profiles Profile { get; set; } = null!;
        public Contents Content { get; set; } = null!;
    }
}

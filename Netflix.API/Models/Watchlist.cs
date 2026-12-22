using System.Reflection.Metadata;

namespace Netflix.API.Models
{
    public class Watchlist
    {
        public long Id { get; set; }
        public long ProfileId { get; set; }
        public long ContentId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public Profiles Profile { get; set; } = null!;
        public Contents Content { get; set; } = null!;
    }
}

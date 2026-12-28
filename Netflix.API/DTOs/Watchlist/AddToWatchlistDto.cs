using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Watchlist
{
    public class AddToWatchlistDto
    {
        [Required]
        public string ProfileId { get; set; } = string.Empty;
        [Required]
        public string ContentId { get; set; } = string.Empty;
    }
}

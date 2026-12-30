using System.ComponentModel.DataAnnotations;

namespace Netflix.API.DTOs.Favorites
{
    public class CreateFavoriteDto
    {
        [Required]
        public string ProfileId { get; set; } = string.Empty;

        [Required]
        public string ContentId { get; set; } = string.Empty;
    }
}